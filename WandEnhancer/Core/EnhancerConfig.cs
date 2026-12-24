using System.Collections.Generic;

namespace WandEnhancer.Core
{
    internal sealed class EnhancerConfig
    {
        public bool EnableRemotePanel { get; set; }
        public string RemotePanelUrl { get; set; }
        public IDictionary<string, object> Options { get; set; } = new Dictionary<string, object>();
    }
}
