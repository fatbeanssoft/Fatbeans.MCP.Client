using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.ResponserFeature
{
    internal sealed class ResponserServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal ResponserServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<ResponserRuleListResult> RuleList()
        {
            return _pipeInvoker.InvokeTyped<ResponserRuleListResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleList, null);
        }

        internal TypedPipeResponse<ResponserRuleResult> RuleCreate(
            string ruleId = null,
            string ruleName = null,
            int? sortId = null,
            string srcIP = null,
            int? srcPort = null,
            int? delayTime = null,
            bool? isEnable = null,
            string searchGridJson = null,
            string searchHex = null,
            string responseHex = null,
            string advStepRuleJson = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (!string.IsNullOrWhiteSpace(ruleName))
                parameters["ruleName"] = ruleName;
            if (sortId.HasValue)
                parameters["sortId"] = sortId.Value;
            if (srcIP != null)
                parameters["srcIP"] = srcIP;
            if (srcPort.HasValue)
                parameters["srcPort"] = srcPort.Value;
            if (delayTime.HasValue)
                parameters["delayTime"] = delayTime.Value;
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;
            if (!string.IsNullOrWhiteSpace(searchGridJson))
                parameters["searchGridJson"] = searchGridJson;
            if (!string.IsNullOrWhiteSpace(searchHex))
                parameters["searchHex"] = searchHex;
            if (!string.IsNullOrWhiteSpace(responseHex))
                parameters["responseHex"] = responseHex;
            if (advStepRuleJson != null)
                parameters["advStepRuleJson"] = advStepRuleJson;

            return _pipeInvoker.InvokeTyped<ResponserRuleResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleCreate, parameters);
        }

        internal TypedPipeResponse<ResponserRuleResult> RuleUpdate(
            string ruleId,
            string ruleName = null,
            int? sortId = null,
            string srcIP = null,
            int? srcPort = null,
            int? delayTime = null,
            bool? isEnable = null,
            string searchGridJson = null,
            string searchHex = null,
            string responseHex = null,
            string advStepRuleJson = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleName != null)
                parameters["ruleName"] = ruleName;
            if (sortId.HasValue)
                parameters["sortId"] = sortId.Value;
            if (srcIP != null)
                parameters["srcIP"] = srcIP;
            if (srcPort.HasValue)
                parameters["srcPort"] = srcPort.Value;
            if (delayTime.HasValue)
                parameters["delayTime"] = delayTime.Value;
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;
            if (searchGridJson != null)
                parameters["searchGridJson"] = searchGridJson;
            if (searchHex != null)
                parameters["searchHex"] = searchHex;
            if (responseHex != null)
                parameters["responseHex"] = responseHex;
            if (advStepRuleJson != null)
                parameters["advStepRuleJson"] = advStepRuleJson;

            return _pipeInvoker.InvokeTyped<ResponserRuleResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleUpdate, parameters);
        }

        internal TypedPipeResponse<ResponserRuleActionResult> RuleDelete(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);

            return _pipeInvoker.InvokeTyped<ResponserRuleActionResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleDelete, parameters);
        }

        internal TypedPipeResponse<ResponserRuleActionResult> RuleEnable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);

            return _pipeInvoker.InvokeTyped<ResponserRuleActionResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleEnable, parameters);
        }

        internal TypedPipeResponse<ResponserRuleActionResult> RuleDisable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);

            return _pipeInvoker.InvokeTyped<ResponserRuleActionResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleDisable, parameters);
        }

        internal TypedPipeResponse<ResponserRuleActionResult> RuleClone(string ruleId = null, string[] ruleIds = null, string newRuleName = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            if (!string.IsNullOrWhiteSpace(newRuleName))
                parameters["newRuleName"] = newRuleName;

            return _pipeInvoker.InvokeTyped<ResponserRuleActionResult>(Fatbeans.MCP.Responser.ResponserMethodNames.RuleClone, parameters);
        }
    }
}
