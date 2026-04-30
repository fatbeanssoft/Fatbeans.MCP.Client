using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.RedirectFeature
{
    public sealed class RedirectServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal RedirectServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<RedirectRuleListResult> List()
        {
            return _pipeInvoker.InvokeTyped<RedirectRuleListResult>(RedirectMethodNames.List, null);
        }

        internal TypedPipeResponse<RedirectRuleResult> AddTcp(string ruleId = null, string ruleName = null, string orgTarget = null, string redirectTarget = null, bool? isEnable = null)
        {
            JObject parameters = new JObject();
            if (ruleId != null)
                parameters["ruleId"] = ruleId;
            if (ruleName != null)
                parameters["ruleName"] = ruleName;
            if (orgTarget != null)
                parameters["orgTarget"] = orgTarget;
            if (redirectTarget != null)
                parameters["redirectTarget"] = redirectTarget;
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;
            return _pipeInvoker.InvokeTyped<RedirectRuleResult>(RedirectMethodNames.AddTcp, parameters);
        }

        internal TypedPipeResponse<RedirectRuleResult> AddHttp(string ruleId = null, string ruleName = null, string orgTarget = null, string redirectTarget = null, string[] excludes = null, string excludesText = null, bool? isEnable = null)
        {
            JObject parameters = new JObject();
            if (ruleId != null)
                parameters["ruleId"] = ruleId;
            if (ruleName != null)
                parameters["ruleName"] = ruleName;
            if (orgTarget != null)
                parameters["orgTarget"] = orgTarget;
            if (redirectTarget != null)
                parameters["redirectTarget"] = redirectTarget;
            if (excludes != null)
                parameters["excludes"] = JArray.FromObject(excludes);
            if (excludesText != null)
                parameters["excludesText"] = excludesText;
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;
            return _pipeInvoker.InvokeTyped<RedirectRuleResult>(RedirectMethodNames.AddHttp, parameters);
        }

        internal TypedPipeResponse<RedirectRuleActionResult> Delete(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (ruleId != null)
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            return _pipeInvoker.InvokeTyped<RedirectRuleActionResult>(RedirectMethodNames.Delete, parameters);
        }

        internal TypedPipeResponse<RedirectRuleActionResult> RuleEnable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (ruleId != null)
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            return _pipeInvoker.InvokeTyped<RedirectRuleActionResult>(RedirectMethodNames.RuleEnable, parameters);
        }

        internal TypedPipeResponse<RedirectRuleActionResult> RuleDisable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (ruleId != null)
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            return _pipeInvoker.InvokeTyped<RedirectRuleActionResult>(RedirectMethodNames.RuleDisable, parameters);
        }

        internal TypedPipeResponse<RedirectRuleActionResult> RuleClone(string ruleId = null, string[] ruleIds = null, string newRuleName = null)
        {
            JObject parameters = new JObject();
            if (ruleId != null)
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            if (newRuleName != null)
                parameters["newRuleName"] = newRuleName;
            return _pipeInvoker.InvokeTyped<RedirectRuleActionResult>(RedirectMethodNames.RuleClone, parameters);
        }
    }
}
