using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AssembleX.Core.DTOs;
using AssembleX.Core.Enums;
using AssembleX.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Managers
{
    public class AiBuildAssistantService : IAiBuildAssistantService
    {
        private readonly IPcBuildManager _buildManager;
        private readonly IComponentManager _componentManager;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly ILogger<AiBuildAssistantService> _logger;

        public AiBuildAssistantService(
            IPcBuildManager buildManager,
            IComponentManager componentManager,
            IConfiguration configuration,
            HttpClient httpClient,
            ILogger<AiBuildAssistantService> logger)
        {
            _buildManager = buildManager;
            _componentManager = componentManager;
            _configuration = configuration;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<AiBuildChatResponseDto> ProcessBuildQueryAsync(int buildId, string userPrompt)
        {
            try
            {
                var build = await _buildManager.GetBuildByIdAsync(buildId);
                if (build == null)
                {
                    return new AiBuildChatResponseDto
                    {
                        Success = false,
                        Reply = "I couldn't find this PC build in the system.",
                        ErrorMessage = "Build not found."
                    };
                }

                // 1. Check for GEMINI_API_KEY (user-secrets, appsettings, or env var)
                // Filter out stale/invalid OAuth tokens (starting with AQ.) in favor of standard AIzaSy keys
                var candidateKey = NullIfEmpty(_configuration["GEMINI_API_KEY"])
                    ?? NullIfEmpty(_configuration["AiAssistant:ApiKey"])
                    ?? NullIfEmpty(System.Environment.GetEnvironmentVariable("GEMINI_API_KEY"));

                string? apiKey = candidateKey;
                if (!string.IsNullOrWhiteSpace(apiKey) && apiKey.StartsWith("AQ."))
                {
                    _logger.LogWarning("Detected stale OAuth token instead of Gemini API key (starts with AQ.). Checking fallbacks...");
                    apiKey = NullIfEmpty(_configuration["AiAssistant:ApiKey"]);
                }

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    return new AiBuildChatResponseDto
                    {
                        Success = false,
                        Reply = "⚠️ **API Key Missing**: `GEMINI_API_KEY` is not set in `dotnet user-secrets` or environment variables.",
                        ErrorMessage = "GEMINI_API_KEY is not configured."
                    };
                }

                _logger.LogInformation("Processing AI build query using Gemini API key prefix: {KeyPrefix}...", apiKey.Substring(0, Math.Min(6, apiKey.Length)));
                return await ExecuteExternalLlmAgentAsync(build, userPrompt, apiKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing AI build query for build {BuildId}", buildId);
                return new AiBuildChatResponseDto
                {
                    Success = false,
                    Reply = $"❌ **Exception**: {ex.Message}",
                    ErrorMessage = ex.ToString()
                };
            }
        }

        private async Task<AiBuildChatResponseDto?> ExecuteExternalLlmAgentAsync(PcBuildDto build, string userPrompt, string apiKey)
        {
            var model = _configuration["AiAssistant:Model"];
            if (string.IsNullOrWhiteSpace(model))
            {
                model = "gemini-3.1-flash-lite";
            }

            var currentParts = build.Items.Select(i => new
            {
                Slot = i.SlotType.ToString(),
                CategorySlug = GetCategorySlug(i.SlotType),
                ComponentId = i.ComponentId,
                Name = i.ComponentModelName,
                Price = i.UnitPriceAtAddition,
                Wattage = i.EstimatedWattage,
                Socket = i.Socket
            }).ToList();

            // Search catalog candidates across categories so LLM has real IDs
            var catalogCandidates = new List<object>();
            var categoriesToQuery = new[] { "gpu", "cpu", "ram", "power-supply", "motherboard", "storage", "case", "cpu-cooler" };
            
            foreach (var cat in categoriesToQuery)
            {
                var searchRes = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto
                {
                    CategorySlug = cat,
                    PageSize = 3
                });
                
                foreach (var item in searchRes.Items)
                {
                    catalogCandidates.Add(new
                    {
                        Id = item.Id,
                        Name = item.ModelName,
                        CategorySlug = item.CategorySlug,
                        Manufacturer = item.ManufacturerName,
                        Price = item.BasePrice,
                        Wattage = item.EstimatedWattage,
                        Socket = item.Socket
                    });
                }
            }

            var systemPrompt = $@"You are AssembleX AI, an expert PC hardware builder assistant.
The user is currently configuring PC Build #{build.Id} named '{build.BuildName}'.
Current Total Price: ${build.TotalPrice:F2}
Current Total Wattage: {build.TotalWattage}W

CURRENT BUILD SLOTS & PARTS:
{JsonSerializer.Serialize(currentParts)}

HARDWARE CATALOG POOL (Use ONLY these real candidate IDs when proposing changes):
{JsonSerializer.Serialize(catalogCandidates)}

INSTRUCTIONS:
1. Carefully analyze the user prompt and the current build.
2. If the user asks for upgrades, budget cuts, optimization, or replacements, select matching parts from the HARDWARE CATALOG POOL with their exact IDs.
3. Return your response STRICTLY as a JSON object matching this schema:
{{
  ""reply"": ""<Markdown formatted conversational explanation of your recommendations and trade-offs>"",
  ""changes"": [
    {{
      ""slotType"": ""<Cpu|Motherboard|Gpu|Ram|Storage|PowerSupply|Case|CpuCooler>"",
      ""categorySlug"": ""<cpu|motherboard|gpu|ram|storage|power-supply|case|cpu-cooler>"",
      ""action"": ""replace"",
      ""oldComponentName"": ""<name of existing part or null>"",
      ""newComponentId"": <id integer>,
      ""newComponentName"": ""<exact name of new component>"",
      ""newPrice"": <price decimal>,
      ""estimatedWattage"": <wattage int>,
      ""socket"": ""<socket string or null>"",
      ""reason"": ""<short reason>""
    }}
  ]
}}
Do NOT output anything outside the JSON object.";

            var requestBody = new
            {
                contents = new object[]
                {
                    new
                    {
                        role = "user",
                        parts = new object[]
                        {
                            new { text = $"{systemPrompt}\n\nUSER QUERY:\n{userPrompt}" }
                        }
                    }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    temperature = 0.4
                }
            };

            var generateUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
            using var request = new HttpRequestMessage(HttpMethod.Post, generateUrl);
            request.Headers.Add("x-goog-api-key", apiKey.Trim());
            request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Network error calling Gemini API");
                return new AiBuildChatResponseDto
                {
                    Success = false,
                    Reply = "❌ **Network error** connecting to Gemini API. Please check your internet connection and try again.",
                    ErrorMessage = ex.Message
                };
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Gemini API returned status {Status}: {Error}", response.StatusCode, errorText);
                return new AiBuildChatResponseDto
                {
                    Success = false,
                    Reply = $"❌ **Gemini API Error (HTTP {(int)response.StatusCode} {response.StatusCode})**:\n```json\n{errorText}\n```",
                    ErrorMessage = errorText
                };
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            string? content = null;

            try
            {
                using var doc = JsonDocument.Parse(responseJson);
                if (doc.RootElement.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
                {
                    var candidate = candidates[0];
                    if (candidate.TryGetProperty("content", out var cObj) && cObj.TryGetProperty("parts", out var parts) && parts.GetArrayLength() > 0)
                    {
                        content = parts[0].GetProperty("text").GetString();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse JSON envelope from Gemini API: {ResponseJson}", responseJson);
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                return new AiBuildChatResponseDto
                {
                    Success = false,
                    Reply = $"⚠️ **No output generated by model**.\nAPI Response:\n```json\n{responseJson}\n```",
                    ErrorMessage = "Empty candidate response from Gemini API."
                };
            }

            try
            {
                var parsed = JsonSerializer.Deserialize<LlmResponsePayload>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (parsed != null && (!string.IsNullOrWhiteSpace(parsed.Reply) || (parsed.Changes != null && parsed.Changes.Count > 0)))
                {
                    return new AiBuildChatResponseDto
                    {
                        Success = true,
                        Reply = parsed.Reply ?? "Here are my recommended modifications:",
                        Changes = parsed.Changes?.Select(c => new AiProposedChangeDto
                        {
                            SlotType = c.SlotType ?? "Gpu",
                            CategorySlug = c.CategorySlug ?? GetCategorySlugFromString(c.SlotType),
                            Action = c.Action ?? "replace",
                            OldComponentName = c.OldComponentName,
                            NewComponentId = c.NewComponentId,
                            NewComponentName = c.NewComponentName ?? string.Empty,
                            NewPrice = c.NewPrice,
                            EstimatedWattage = c.EstimatedWattage,
                            Socket = c.Socket,
                            Reason = c.Reason
                        }).ToList() ?? new List<AiProposedChangeDto>()
                    };
                }
            }
            catch
            {
                // If the model returned plain markdown text instead of JSON
            }

            return new AiBuildChatResponseDto
            {
                Success = true,
                Reply = content,
                Changes = new List<AiProposedChangeDto>()
            };
        }

        private async Task<AiBuildChatResponseDto> ExecuteInternalCatalogEngineAsync(PcBuildDto build, string userPrompt)
        {
            var lower = userPrompt.ToLowerInvariant();
            var changes = new List<AiProposedChangeDto>();
            var reply = new StringBuilder();

            var currentGpu = build.Items.FirstOrDefault(i => i.SlotType == ComponentSlotType.Gpu);
            var currentCpu = build.Items.FirstOrDefault(i => i.SlotType == ComponentSlotType.Cpu);
            var currentRam = build.Items.FirstOrDefault(i => i.SlotType == ComponentSlotType.Ram);
            var currentPsu = build.Items.FirstOrDefault(i => i.SlotType == ComponentSlotType.PowerSupply);
            var currentMobo = build.Items.FirstOrDefault(i => i.SlotType == ComponentSlotType.Motherboard);
            var currentCooler = build.Items.FirstOrDefault(i => i.SlotType == ComponentSlotType.CpuCooler);

            // Intent detection: 1440p / 4k / GPU upgrade
            if (lower.Contains("gpu") || lower.Contains("graphics") || lower.Contains("1440p") || lower.Contains("4k") || lower.Contains("gaming") || lower.Contains("fps"))
            {
                var gpus = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto
                {
                    CategorySlug = "gpu",
                    PageSize = 10,
                    SortBy = lower.Contains("budget") || lower.Contains("cheap") ? "price-asc" : "price-desc"
                });

                var currentGpuPrice = currentGpu?.UnitPriceAtAddition ?? 0;
                var targetGpu = gpus.Items
                    .Where(g => g.Id != currentGpu?.ComponentId)
                    .OrderBy(g => Math.Abs(g.BasePrice - (currentGpuPrice > 0 ? currentGpuPrice * 1.35m : 550m)))
                    .FirstOrDefault() ?? gpus.Items.FirstOrDefault();

                if (targetGpu != null)
                {
                    changes.Add(new AiProposedChangeDto
                    {
                        SlotType = "Gpu",
                        CategorySlug = "gpu",
                        Action = currentGpu != null ? "replace" : "add",
                        OldComponentName = currentGpu?.ComponentModelName,
                        NewComponentId = targetGpu.Id,
                        NewComponentName = targetGpu.ModelName,
                        ManufacturerName = targetGpu.ManufacturerName,
                        NewPrice = targetGpu.BasePrice,
                        PriceDelta = targetGpu.BasePrice - currentGpuPrice,
                        EstimatedWattage = targetGpu.EstimatedWattage,
                        ImageUrl = targetGpu.ImageUrl,
                        BackupSvgUrl = targetGpu.BackupSvgUrl,
                        Reason = "Higher compute units and VRAM for improved graphical fidelity and frame rates."
                    });

                    reply.AppendLine($"### 🎮 GPU Recommendation\nI've selected the **{targetGpu.ModelName}** (${targetGpu.BasePrice:F2}). It delivers substantial frame-rate improvements in modern titles and provides the graphical horsepower needed for demanding resolutions.\n");
                }
            }

            // Intent detection: CPU / Processor upgrade / Multitasking
            if (lower.Contains("cpu") || lower.Contains("processor") || lower.Contains("bottleneck") || lower.Contains("render") || lower.Contains("stream"))
            {
                var currentSocket = currentMobo?.Socket ?? currentCpu?.Socket;
                var cpus = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto
                {
                    CategorySlug = "cpu",
                    Socket = currentSocket,
                    PageSize = 10
                });

                var currentCpuPrice = currentCpu?.UnitPriceAtAddition ?? 0;
                var targetCpu = cpus.Items
                    .Where(c => c.Id != currentCpu?.ComponentId)
                    .OrderByDescending(c => c.BasePrice)
                    .FirstOrDefault() ?? cpus.Items.FirstOrDefault();

                if (targetCpu != null && targetCpu.Id != currentCpu?.ComponentId)
                {
                    changes.Add(new AiProposedChangeDto
                    {
                        SlotType = "Cpu",
                        CategorySlug = "cpu",
                        Action = currentCpu != null ? "replace" : "add",
                        OldComponentName = currentCpu?.ComponentModelName,
                        NewComponentId = targetCpu.Id,
                        NewComponentName = targetCpu.ModelName,
                        ManufacturerName = targetCpu.ManufacturerName,
                        NewPrice = targetCpu.BasePrice,
                        PriceDelta = targetCpu.BasePrice - currentCpuPrice,
                        EstimatedWattage = targetCpu.EstimatedWattage,
                        Socket = targetCpu.Socket,
                        ImageUrl = targetCpu.ImageUrl,
                        BackupSvgUrl = targetCpu.BackupSvgUrl,
                        Reason = "Higher clock speeds and core counts to eliminate processing bottlenecks."
                    });

                    reply.AppendLine($"### ⚡ Processor Optimization\nUpgraded to **{targetCpu.ModelName}** (${targetCpu.BasePrice:F2}) on socket `{targetCpu.Socket}` for smooth multitasking and zero CPU bottlenecks.\n");
                }
            }

            // Intent detection: RAM / Memory
            if (lower.Contains("ram") || lower.Contains("memory") || lower.Contains("32gb") || lower.Contains("64gb"))
            {
                var rams = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto
                {
                    CategorySlug = "ram",
                    PageSize = 6
                });

                var targetRam = rams.Items.FirstOrDefault(r => r.Id != currentRam?.ComponentId) ?? rams.Items.FirstOrDefault();
                if (targetRam != null && targetRam.Id != currentRam?.ComponentId)
                {
                    var oldPrice = currentRam?.UnitPriceAtAddition ?? 0;
                    changes.Add(new AiProposedChangeDto
                    {
                        SlotType = "Ram",
                        CategorySlug = "ram",
                        Action = currentRam != null ? "replace" : "add",
                        OldComponentName = currentRam?.ComponentModelName,
                        NewComponentId = targetRam.Id,
                        NewComponentName = targetRam.ModelName,
                        ManufacturerName = targetRam.ManufacturerName,
                        NewPrice = targetRam.BasePrice,
                        PriceDelta = targetRam.BasePrice - oldPrice,
                        EstimatedWattage = targetRam.EstimatedWattage,
                        ImageUrl = targetRam.ImageUrl,
                        BackupSvgUrl = targetRam.BackupSvgUrl,
                        Reason = "High-speed memory kit for optimal bandwidth and frame pacing."
                    });

                    reply.AppendLine($"### 🧠 Memory Upgrade\nConfigured **{targetRam.ModelName}** (${targetRam.BasePrice:F2}) to ensure high memory bandwidth and prevent hitching in memory-intensive games.\n");
                }
            }

            // Intent detection: Power / PSU / Wattage check
            if (lower.Contains("psu") || lower.Contains("power") || lower.Contains("watt") || lower.Contains("safe") || changes.Any(c => c.SlotType == "Gpu"))
            {
                var currentTotalWatt = build.TotalWattage + changes.Sum(c => c.EstimatedWattage);
                if (currentPsu == null || currentTotalWatt > 550)
                {
                    var psus = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto
                    {
                        CategorySlug = "power-supply",
                        PageSize = 8
                    });

                    var targetPsu = psus.Items.OrderByDescending(p => p.BasePrice).FirstOrDefault(p => p.Id != currentPsu?.ComponentId);
                    if (targetPsu != null && targetPsu.Id != currentPsu?.ComponentId && !changes.Any(c => c.SlotType == "PowerSupply"))
                    {
                        var oldPrice = currentPsu?.UnitPriceAtAddition ?? 0;
                        changes.Add(new AiProposedChangeDto
                        {
                            SlotType = "PowerSupply",
                            CategorySlug = "power-supply",
                            Action = currentPsu != null ? "replace" : "add",
                            OldComponentName = currentPsu?.ComponentModelName,
                            NewComponentId = targetPsu.Id,
                            NewComponentName = targetPsu.ModelName,
                            ManufacturerName = targetPsu.ManufacturerName,
                            NewPrice = targetPsu.BasePrice,
                            PriceDelta = targetPsu.BasePrice - oldPrice,
                            EstimatedWattage = targetPsu.EstimatedWattage,
                            ImageUrl = targetPsu.ImageUrl,
                            BackupSvgUrl = targetPsu.BackupSvgUrl,
                            Reason = "Ensures clean power delivery and safe transient wattage headroom."
                        });

                        reply.AppendLine($"### 🔌 Power Supply Headroom\nSelected **{targetPsu.ModelName}** (${targetPsu.BasePrice:F2}) to provide stable, efficient power delivery with headroom for system peaks.\n");
                    }
                }
            }

            // Intent detection: Cooling / Cooler
            if (lower.Contains("cool") || lower.Contains("temp") || lower.Contains("aio") || lower.Contains("fan") || lower.Contains("quiet"))
            {
                var coolers = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto
                {
                    CategorySlug = "cpu-cooler",
                    PageSize = 6
                });

                var targetCooler = coolers.Items.FirstOrDefault(c => c.Id != currentCooler?.ComponentId) ?? coolers.Items.FirstOrDefault();
                if (targetCooler != null && targetCooler.Id != currentCooler?.ComponentId && !changes.Any(c => c.SlotType == "CpuCooler"))
                {
                    var oldPrice = currentCooler?.UnitPriceAtAddition ?? 0;
                    changes.Add(new AiProposedChangeDto
                    {
                        SlotType = "CpuCooler",
                        CategorySlug = "cpu-cooler",
                        Action = currentCooler != null ? "replace" : "add",
                        OldComponentName = currentCooler?.ComponentModelName,
                        NewComponentId = targetCooler.Id,
                        NewComponentName = targetCooler.ModelName,
                        ManufacturerName = targetCooler.ManufacturerName,
                        NewPrice = targetCooler.BasePrice,
                        PriceDelta = targetCooler.BasePrice - oldPrice,
                        EstimatedWattage = targetCooler.EstimatedWattage,
                        ImageUrl = targetCooler.ImageUrl,
                        BackupSvgUrl = targetCooler.BackupSvgUrl,
                        Reason = "Superior thermal dissipation for lower noise and sustained boost clocks."
                    });

                    reply.AppendLine($"### ❄️ Cooling Upgrade\nSelected **{targetCooler.ModelName}** (${targetCooler.BasePrice:F2}) for whisper-quiet acoustics and thermal control.\n");
                }
            }

            // If prompt was general (e.g. "optimize my build" or "what should I change?"), provide a comprehensive upgrade
            if (changes.Count == 0)
            {
                var gpus = await _componentManager.GetFilteredComponentsAsync(new ComponentFilterDto { CategorySlug = "gpu", PageSize = 4 });
                var bestGpu = gpus.Items.FirstOrDefault(g => g.Id != currentGpu?.ComponentId);
                if (bestGpu != null)
                {
                    changes.Add(new AiProposedChangeDto
                    {
                        SlotType = "Gpu",
                        CategorySlug = "gpu",
                        Action = currentGpu != null ? "replace" : "add",
                        OldComponentName = currentGpu?.ComponentModelName,
                        NewComponentId = bestGpu.Id,
                        NewComponentName = bestGpu.ModelName,
                        ManufacturerName = bestGpu.ManufacturerName,
                        NewPrice = bestGpu.BasePrice,
                        PriceDelta = bestGpu.BasePrice - (currentGpu?.UnitPriceAtAddition ?? 0),
                        EstimatedWattage = bestGpu.EstimatedWattage,
                        ImageUrl = bestGpu.ImageUrl,
                        BackupSvgUrl = bestGpu.BackupSvgUrl,
                        Reason = "Optimized price-to-performance graphics card for this rig."
                    });
                }

                reply.AppendLine($"I reviewed your build **'{build.BuildName}'** against our catalog. Based on component synergy and performance balance, I've prepared a recommended configuration adjustment below.");
            }

            return new AiBuildChatResponseDto
            {
                Success = true,
                Reply = reply.ToString().Trim(),
                Changes = changes
            };
        }

        private static string GetCategorySlug(ComponentSlotType slotType) => slotType switch
        {
            ComponentSlotType.Cpu => "cpu",
            ComponentSlotType.Motherboard => "motherboard",
            ComponentSlotType.Gpu => "gpu",
            ComponentSlotType.Ram => "ram",
            ComponentSlotType.Storage => "storage",
            ComponentSlotType.PowerSupply => "power-supply",
            ComponentSlotType.Case => "case",
            ComponentSlotType.CpuCooler => "cpu-cooler",
            _ => "gpu"
        };

        private static string GetCategorySlugFromString(string? slotType) => (slotType?.ToLowerInvariant()) switch
        {
            "cpu" => "cpu",
            "motherboard" => "motherboard",
            "gpu" => "gpu",
            "ram" => "ram",
            "storage" => "storage",
            "powersupply" or "power-supply" or "psu" => "power-supply",
            "case" => "case",
            "cpucooler" or "cpu-cooler" or "cooler" => "cpu-cooler",
            _ => "gpu"
        };

        private class LlmResponsePayload
        {
            [JsonPropertyName("reply")]
            public string? Reply { get; set; }

            [JsonPropertyName("changes")]
            public List<LlmProposedChangeItem>? Changes { get; set; }
        }

        private class LlmProposedChangeItem
        {
            [JsonPropertyName("slotType")]
            public string? SlotType { get; set; }

            [JsonPropertyName("categorySlug")]
            public string? CategorySlug { get; set; }

            [JsonPropertyName("action")]
            public string? Action { get; set; }

            [JsonPropertyName("oldComponentName")]
            public string? OldComponentName { get; set; }

            [JsonPropertyName("newComponentId")]
            public int NewComponentId { get; set; }

            [JsonPropertyName("newComponentName")]
            public string? NewComponentName { get; set; }

            [JsonPropertyName("newPrice")]
            public decimal NewPrice { get; set; }

            [JsonPropertyName("estimatedWattage")]
            public int EstimatedWattage { get; set; }

            [JsonPropertyName("socket")]
            public string? Socket { get; set; }

            [JsonPropertyName("reason")]
            public string? Reason { get; set; }
        }

        /// <summary>
        /// Returns null if the string is null, empty, or whitespace; otherwise returns the original string.
        /// Used to make null-coalescing chains work with empty config values.
        /// </summary>
        private static string? NullIfEmpty(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
