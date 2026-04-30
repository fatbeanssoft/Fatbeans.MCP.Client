using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;
using System;

namespace Fatbeans.MCP.Client.Features.ModifyFeature
{
    internal sealed class ModifyServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal ModifyServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<ModifyRuleListResult> RuleList()
        {
            return _pipeInvoker.InvokeTyped<ModifyRuleListResult>(ModifyMethodNames.RuleList, null);
        }

        internal TypedPipeResponse<ModifyRuleResult> RuleCreate(
            string ruleId = null,
            string ruleName = null,
            int? sortId = null,
            int? replaceNumber = null,
            int? currReplaceNumber = null,
            bool? isEnable = null,
            string ruleType = null,
            string searchType = null,
            string replaceType = null,
            string expression = null,
            string searchContent = null,
            string replaceContent = null,
            string searchGridJson = null,
            string replaceGridJson = null,
            string advStepRuleJson = null,
            string fullReplaceGridJson = null,
            string fullAdvStepRuleJson = null,
            string wpeSearchGridJson = null,
            string wpeReplaceGridJson = null,
            string wpeAdvStepRuleJson = null,
            string wpeSearchGridExcludeJson = null,
            bool? wpeChkHead = null,
            string wpeTxtHeadHex = null,
            bool? wpeChkPacketLen = null,
            int? wpeTxtMinPacketLen = null,
            int? wpeTxtMaxPacketLen = null,
            bool? wpeChkSrcIP = null,
            string wpeTxtSrcIP = null,
            bool? wpeChkDstIP = null,
            string wpeTxtDstIP = null,
            bool? wpeChkSrcPort = null,
            int? wpeTxtSrcPort = null,
            bool? wpeChkDstPort = null,
            int? wpeTxtDstPort = null,
            string wpeTxtSearchHex = null,
            string wpeRbModifyLocation = null,
            int? wpetxtModifyLocation2Offset = null,
            bool? wpeIsOnlyReplaceOne = null,
            bool? wpeChkHeadExclude = null,
            string wpeTxtHeadHexExclude = null,
            bool? wpeChkPacketLenExclude = null,
            int? wpeTxtMinPacketLenExclude = null,
            int? wpeTxtMaxPacketLenExclude = null,
            bool? wpeChkSrcIPExclude = null,
            string wpeTxtSrcIPExclude = null,
            bool? wpeChkDstIPExclude = null,
            string wpeTxtDstIPExclude = null,
            bool? wpeChkSrcPortExclude = null,
            int? wpeTxtSrcPortExclude = null,
            bool? wpeChkDstPortExclude = null,
            int? wpeTxtDstPortExclude = null)
        {
            return _pipeInvoker.InvokeTyped<ModifyRuleResult>(ModifyMethodNames.RuleCreate, CreateNormalRuleParameters(
                ruleId,
                ruleName,
                sortId,
                replaceNumber,
                currReplaceNumber,
                isEnable,
                ruleType,
                searchType,
                replaceType,
                expression,
                searchContent,
                replaceContent,
                searchGridJson,
                replaceGridJson,
                advStepRuleJson,
                fullReplaceGridJson,
                fullAdvStepRuleJson,
                wpeSearchGridJson,
                wpeReplaceGridJson,
                wpeAdvStepRuleJson,
                wpeSearchGridExcludeJson,
                wpeChkHead,
                wpeTxtHeadHex,
                wpeChkPacketLen,
                wpeTxtMinPacketLen,
                wpeTxtMaxPacketLen,
                wpeChkSrcIP,
                wpeTxtSrcIP,
                wpeChkDstIP,
                wpeTxtDstIP,
                wpeChkSrcPort,
                wpeTxtSrcPort,
                wpeChkDstPort,
                wpeTxtDstPort,
                wpeTxtSearchHex,
                wpeRbModifyLocation,
                wpetxtModifyLocation2Offset,
                wpeIsOnlyReplaceOne,
                wpeChkHeadExclude,
                wpeTxtHeadHexExclude,
                wpeChkPacketLenExclude,
                wpeTxtMinPacketLenExclude,
                wpeTxtMaxPacketLenExclude,
                wpeChkSrcIPExclude,
                wpeTxtSrcIPExclude,
                wpeChkDstIPExclude,
                wpeTxtDstIPExclude,
                wpeChkSrcPortExclude,
                wpeTxtSrcPortExclude,
                wpeChkDstPortExclude,
                wpeTxtDstPortExclude));
        }

        internal TypedPipeResponse<ModifyRuleResult> RuleUpdate(
            string ruleId,
            string ruleName = null,
            int? sortId = null,
            int? replaceNumber = null,
            int? currReplaceNumber = null,
            bool? isEnable = null,
            string ruleType = null,
            string searchType = null,
            string replaceType = null,
            string expression = null,
            string searchContent = null,
            string replaceContent = null,
            string searchGridJson = null,
            string replaceGridJson = null,
            string advStepRuleJson = null,
            string fullReplaceGridJson = null,
            string fullAdvStepRuleJson = null,
            string wpeSearchGridJson = null,
            string wpeReplaceGridJson = null,
            string wpeAdvStepRuleJson = null,
            string wpeSearchGridExcludeJson = null,
            bool? wpeChkHead = null,
            string wpeTxtHeadHex = null,
            bool? wpeChkPacketLen = null,
            int? wpeTxtMinPacketLen = null,
            int? wpeTxtMaxPacketLen = null,
            bool? wpeChkSrcIP = null,
            string wpeTxtSrcIP = null,
            bool? wpeChkDstIP = null,
            string wpeTxtDstIP = null,
            bool? wpeChkSrcPort = null,
            int? wpeTxtSrcPort = null,
            bool? wpeChkDstPort = null,
            int? wpeTxtDstPort = null,
            string wpeTxtSearchHex = null,
            string wpeRbModifyLocation = null,
            int? wpetxtModifyLocation2Offset = null,
            bool? wpeIsOnlyReplaceOne = null,
            bool? wpeChkHeadExclude = null,
            string wpeTxtHeadHexExclude = null,
            bool? wpeChkPacketLenExclude = null,
            int? wpeTxtMinPacketLenExclude = null,
            int? wpeTxtMaxPacketLenExclude = null,
            bool? wpeChkSrcIPExclude = null,
            string wpeTxtSrcIPExclude = null,
            bool? wpeChkDstIPExclude = null,
            string wpeTxtDstIPExclude = null,
            bool? wpeChkSrcPortExclude = null,
            int? wpeTxtSrcPortExclude = null,
            bool? wpeChkDstPortExclude = null,
            int? wpeTxtDstPortExclude = null)
        {
            JObject parameters = CreateNormalRuleParameters(
                ruleId,
                ruleName,
                sortId,
                replaceNumber,
                currReplaceNumber,
                isEnable,
                ruleType,
                searchType,
                replaceType,
                expression,
                searchContent,
                replaceContent,
                searchGridJson,
                replaceGridJson,
                advStepRuleJson,
                fullReplaceGridJson,
                fullAdvStepRuleJson,
                wpeSearchGridJson,
                wpeReplaceGridJson,
                wpeAdvStepRuleJson,
                wpeSearchGridExcludeJson,
                wpeChkHead,
                wpeTxtHeadHex,
                wpeChkPacketLen,
                wpeTxtMinPacketLen,
                wpeTxtMaxPacketLen,
                wpeChkSrcIP,
                wpeTxtSrcIP,
                wpeChkDstIP,
                wpeTxtDstIP,
                wpeChkSrcPort,
                wpeTxtSrcPort,
                wpeChkDstPort,
                wpeTxtDstPort,
                wpeTxtSearchHex,
                wpeRbModifyLocation,
                wpetxtModifyLocation2Offset,
                wpeIsOnlyReplaceOne,
                wpeChkHeadExclude,
                wpeTxtHeadHexExclude,
                wpeChkPacketLenExclude,
                wpeTxtMinPacketLenExclude,
                wpeTxtMaxPacketLenExclude,
                wpeChkSrcIPExclude,
                wpeTxtSrcIPExclude,
                wpeChkDstIPExclude,
                wpeTxtDstIPExclude,
                wpeChkSrcPortExclude,
                wpeTxtSrcPortExclude,
                wpeChkDstPortExclude,
                wpeTxtDstPortExclude);
            return _pipeInvoker.InvokeTyped<ModifyRuleResult>(ModifyMethodNames.RuleUpdate, parameters);
        }

        internal TypedPipeResponse<ModifyRuleResult> RuleCreateHttp(
            string ruleId = null,
            string ruleName = null,
            int? sortId = null,
            int? replaceNumber = null,
            int? currReplaceNumber = null,
            bool? isEnable = null,
            string expression = null,
            string requestReplaceType = null,
            string requestSearchText = null,
            string requestReplaceText = null,
            string requestSearchHexJson = null,
            string requestReplaceHexJson = null,
            string responseReplaceType = null,
            string responseSearchText = null,
            string responseReplaceText = null,
            string responseSearchHexJson = null,
            string responseReplaceHexJson = null,
            string urlQueryReplacesJson = null,
            string requestHeadReplacesJson = null,
            string responseHeadReplacesJson = null)
        {
            return _pipeInvoker.InvokeTyped<ModifyRuleResult>(ModifyMethodNames.RuleCreateHttp, CreateHttpRuleParameters(
                ruleId,
                ruleName,
                sortId,
                replaceNumber,
                currReplaceNumber,
                isEnable,
                expression,
                requestReplaceType,
                requestSearchText,
                requestReplaceText,
                requestSearchHexJson,
                requestReplaceHexJson,
                responseReplaceType,
                responseSearchText,
                responseReplaceText,
                responseSearchHexJson,
                responseReplaceHexJson,
                urlQueryReplacesJson,
                requestHeadReplacesJson,
                responseHeadReplacesJson));
        }

        internal TypedPipeResponse<ModifyRuleResult> RuleUpdateHttp(
            string ruleId,
            string ruleName = null,
            int? sortId = null,
            int? replaceNumber = null,
            int? currReplaceNumber = null,
            bool? isEnable = null,
            string expression = null,
            string requestReplaceType = null,
            string requestSearchText = null,
            string requestReplaceText = null,
            string requestSearchHexJson = null,
            string requestReplaceHexJson = null,
            string responseReplaceType = null,
            string responseSearchText = null,
            string responseReplaceText = null,
            string responseSearchHexJson = null,
            string responseReplaceHexJson = null,
            string urlQueryReplacesJson = null,
            string requestHeadReplacesJson = null,
            string responseHeadReplacesJson = null)
        {
            JObject parameters = CreateHttpRuleParameters(
                ruleId,
                ruleName,
                sortId,
                replaceNumber,
                currReplaceNumber,
                isEnable,
                expression,
                requestReplaceType,
                requestSearchText,
                requestReplaceText,
                requestSearchHexJson,
                requestReplaceHexJson,
                responseReplaceType,
                responseSearchText,
                responseReplaceText,
                responseSearchHexJson,
                responseReplaceHexJson,
                urlQueryReplacesJson,
                requestHeadReplacesJson,
                responseHeadReplacesJson);
            return _pipeInvoker.InvokeTyped<ModifyRuleResult>(ModifyMethodNames.RuleUpdateHttp, parameters);
        }

        internal TypedPipeResponse<ModifyRuleActionResult> RuleDelete(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = CreateRuleIdParameters(ruleId, ruleIds, null);
            return _pipeInvoker.InvokeTyped<ModifyRuleActionResult>(ModifyMethodNames.RuleDelete, parameters);
        }

        internal TypedPipeResponse<ModifyRuleActionResult> RuleEnable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = CreateRuleIdParameters(ruleId, ruleIds, null);
            return _pipeInvoker.InvokeTyped<ModifyRuleActionResult>(ModifyMethodNames.RuleEnable, parameters);
        }

        internal TypedPipeResponse<ModifyRuleActionResult> RuleDisable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = CreateRuleIdParameters(ruleId, ruleIds, null);
            return _pipeInvoker.InvokeTyped<ModifyRuleActionResult>(ModifyMethodNames.RuleDisable, parameters);
        }

        internal TypedPipeResponse<ModifyRuleActionResult> RuleClone(string ruleId = null, string[] ruleIds = null, string newRuleName = null)
        {
            JObject parameters = CreateRuleIdParameters(ruleId, ruleIds, newRuleName);
            return _pipeInvoker.InvokeTyped<ModifyRuleActionResult>(ModifyMethodNames.RuleClone, parameters);
        }

        private static JObject CreateNormalRuleParameters(
            string ruleId,
            string ruleName,
            int? sortId,
            int? replaceNumber,
            int? currReplaceNumber,
            bool? isEnable,
            string ruleType,
            string searchType,
            string replaceType,
            string expression,
            string searchContent,
            string replaceContent,
            string searchGridJson,
            string replaceGridJson,
            string advStepRuleJson,
            string fullReplaceGridJson,
            string fullAdvStepRuleJson,
            string wpeSearchGridJson,
            string wpeReplaceGridJson,
            string wpeAdvStepRuleJson,
            string wpeSearchGridExcludeJson,
            bool? wpeChkHead,
            string wpeTxtHeadHex,
            bool? wpeChkPacketLen,
            int? wpeTxtMinPacketLen,
            int? wpeTxtMaxPacketLen,
            bool? wpeChkSrcIP,
            string wpeTxtSrcIP,
            bool? wpeChkDstIP,
            string wpeTxtDstIP,
            bool? wpeChkSrcPort,
            int? wpeTxtSrcPort,
            bool? wpeChkDstPort,
            int? wpeTxtDstPort,
            string wpeTxtSearchHex,
            string wpeRbModifyLocation,
            int? wpetxtModifyLocation2Offset,
            bool? wpeIsOnlyReplaceOne,
            bool? wpeChkHeadExclude,
            string wpeTxtHeadHexExclude,
            bool? wpeChkPacketLenExclude,
            int? wpeTxtMinPacketLenExclude,
            int? wpeTxtMaxPacketLenExclude,
            bool? wpeChkSrcIPExclude,
            string wpeTxtSrcIPExclude,
            bool? wpeChkDstIPExclude,
            string wpeTxtDstIPExclude,
            bool? wpeChkSrcPortExclude,
            int? wpeTxtSrcPortExclude,
            bool? wpeChkDstPortExclude,
            int? wpeTxtDstPortExclude)
        {
            JObject parameters = new JObject();
            AddString(parameters, "ruleId", ruleId);
            AddString(parameters, "ruleName", ruleName);
            AddInt(parameters, "sortId", sortId);
            AddInt(parameters, "replaceNumber", replaceNumber);
            AddInt(parameters, "currReplaceNumber", currReplaceNumber);
            AddBool(parameters, "isEnable", isEnable);
            AddString(parameters, "ruleType", ruleType);
            AddString(parameters, "searchType", searchType);
            AddString(parameters, "replaceType", replaceType);
            AddString(parameters, "expression", expression);
            AddString(parameters, "searchContent", searchContent);
            AddString(parameters, "replaceContent", replaceContent);
            AddJsonObjectOrString(parameters, "searchGrid", searchGridJson);
            AddJsonObjectOrString(parameters, "replaceGrid", replaceGridJson);
            AddJsonArray(parameters, "advStepRule", advStepRuleJson);
            AddJsonObjectOrString(parameters, "fullReplaceGrid", fullReplaceGridJson);
            AddJsonArray(parameters, "fullAdvStepRule", fullAdvStepRuleJson);
            AddJsonObjectOrString(parameters, "wpeSearchGrid", wpeSearchGridJson);
            AddJsonObjectOrString(parameters, "wpeReplaceGrid", wpeReplaceGridJson);
            AddJsonArray(parameters, "wpeAdvStepRule", wpeAdvStepRuleJson);
            AddJsonObjectOrString(parameters, "wpeSearchGridExclude", wpeSearchGridExcludeJson);
            AddBool(parameters, "wpeChkHead", wpeChkHead);
            AddString(parameters, "wpeTxtHeadHex", wpeTxtHeadHex);
            AddBool(parameters, "wpeChkPacketLen", wpeChkPacketLen);
            AddInt(parameters, "wpeTxtMinPacketLen", wpeTxtMinPacketLen);
            AddInt(parameters, "wpeTxtMaxPacketLen", wpeTxtMaxPacketLen);
            AddBool(parameters, "wpeChkSrcIP", wpeChkSrcIP);
            AddString(parameters, "wpeTxtSrcIP", wpeTxtSrcIP);
            AddBool(parameters, "wpeChkDstIP", wpeChkDstIP);
            AddString(parameters, "wpeTxtDstIP", wpeTxtDstIP);
            AddBool(parameters, "wpeChkSrcPort", wpeChkSrcPort);
            AddInt(parameters, "wpeTxtSrcPort", wpeTxtSrcPort);
            AddBool(parameters, "wpeChkDstPort", wpeChkDstPort);
            AddInt(parameters, "wpeTxtDstPort", wpeTxtDstPort);
            AddString(parameters, "wpeTxtSearchHex", wpeTxtSearchHex);
            AddString(parameters, "wpeRbModifyLocation", wpeRbModifyLocation);
            AddInt(parameters, "wpetxtModifyLocation2Offset", wpetxtModifyLocation2Offset);
            AddBool(parameters, "wpeIsOnlyReplaceOne", wpeIsOnlyReplaceOne);
            AddBool(parameters, "wpeChkHeadExclude", wpeChkHeadExclude);
            AddString(parameters, "wpeTxtHeadHexExclude", wpeTxtHeadHexExclude);
            AddBool(parameters, "wpeChkPacketLenExclude", wpeChkPacketLenExclude);
            AddInt(parameters, "wpeTxtMinPacketLenExclude", wpeTxtMinPacketLenExclude);
            AddInt(parameters, "wpeTxtMaxPacketLenExclude", wpeTxtMaxPacketLenExclude);
            AddBool(parameters, "wpeChkSrcIPExclude", wpeChkSrcIPExclude);
            AddString(parameters, "wpeTxtSrcIPExclude", wpeTxtSrcIPExclude);
            AddBool(parameters, "wpeChkDstIPExclude", wpeChkDstIPExclude);
            AddString(parameters, "wpeTxtDstIPExclude", wpeTxtDstIPExclude);
            AddBool(parameters, "wpeChkSrcPortExclude", wpeChkSrcPortExclude);
            AddInt(parameters, "wpeTxtSrcPortExclude", wpeTxtSrcPortExclude);
            AddBool(parameters, "wpeChkDstPortExclude", wpeChkDstPortExclude);
            AddInt(parameters, "wpeTxtDstPortExclude", wpeTxtDstPortExclude);
            return parameters;
        }

        private static JObject CreateHttpRuleParameters(
            string ruleId,
            string ruleName,
            int? sortId,
            int? replaceNumber,
            int? currReplaceNumber,
            bool? isEnable,
            string expression,
            string requestReplaceType,
            string requestSearchText,
            string requestReplaceText,
            string requestSearchHexJson,
            string requestReplaceHexJson,
            string responseReplaceType,
            string responseSearchText,
            string responseReplaceText,
            string responseSearchHexJson,
            string responseReplaceHexJson,
            string urlQueryReplacesJson,
            string requestHeadReplacesJson,
            string responseHeadReplacesJson)
        {
            JObject parameters = new JObject();
            AddString(parameters, "ruleId", ruleId);
            AddString(parameters, "ruleName", ruleName);
            AddInt(parameters, "sortId", sortId);
            AddInt(parameters, "replaceNumber", replaceNumber);
            AddInt(parameters, "currReplaceNumber", currReplaceNumber);
            AddBool(parameters, "isEnable", isEnable);
            AddString(parameters, "expression", expression);
            AddString(parameters, "requestReplaceType", requestReplaceType);
            AddString(parameters, "requestSearchText", requestSearchText);
            AddString(parameters, "requestReplaceText", requestReplaceText);
            AddJsonObjectOrString(parameters, "requestSearchHex", requestSearchHexJson);
            AddJsonObjectOrString(parameters, "requestReplaceHex", requestReplaceHexJson);
            AddString(parameters, "responseReplaceType", responseReplaceType);
            AddString(parameters, "responseSearchText", responseSearchText);
            AddString(parameters, "responseReplaceText", responseReplaceText);
            AddJsonObjectOrString(parameters, "responseSearchHex", responseSearchHexJson);
            AddJsonObjectOrString(parameters, "responseReplaceHex", responseReplaceHexJson);
            AddJsonObject(parameters, "urlQueryReplaces", urlQueryReplacesJson);
            AddJsonObject(parameters, "requestHeadReplaces", requestHeadReplacesJson);
            AddJsonObject(parameters, "responseHeadReplaces", responseHeadReplacesJson);
            return parameters;
        }

        private static JObject CreateRuleIdParameters(string ruleId, string[] ruleIds, string newRuleName)
        {
            JObject parameters = new JObject();
            AddString(parameters, "ruleId", ruleId);
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            AddString(parameters, "newRuleName", newRuleName);
            return parameters;
        }

        private static void AddString(JObject parameters, string name, string value)
        {
            if (parameters == null || string.IsNullOrWhiteSpace(name) || value == null)
                return;
            parameters[name] = value;
        }

        private static void AddInt(JObject parameters, string name, int? value)
        {
            if (parameters == null || string.IsNullOrWhiteSpace(name) || !value.HasValue)
                return;
            parameters[name] = value.Value;
        }

        private static void AddBool(JObject parameters, string name, bool? value)
        {
            if (parameters == null || string.IsNullOrWhiteSpace(name) || !value.HasValue)
                return;
            parameters[name] = value.Value;
        }

        private static void AddJsonObjectOrString(JObject parameters, string name, string value)
        {
            if (parameters == null || string.IsNullOrWhiteSpace(name) || value == null)
                return;

            string trimmed = value.Trim();
            if (trimmed.StartsWith("{", StringComparison.Ordinal) && trimmed.EndsWith("}", StringComparison.Ordinal))
            {
                parameters[name] = JObject.Parse(trimmed);
                return;
            }

            parameters[name] = value;
        }

        private static void AddJsonArray(JObject parameters, string name, string value)
        {
            if (parameters == null || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value))
                return;
            parameters[name] = JArray.Parse(value);
        }

        private static void AddJsonObject(JObject parameters, string name, string value)
        {
            if (parameters == null || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value))
                return;
            parameters[name] = JObject.Parse(value);
        }
    }
}
