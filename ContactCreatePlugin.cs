using System;
using Microsoft.Xrm.Sdk;

namespace MyPlugin
{
    public class ContactCreatePlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity entity)
            {
                if (entity.LogicalName == "contact")
                {
                    entity["description"] = "Created by Plugin";
                }
            }
        }
    }
}
