using AjaxControlToolkit;
using System.Linq;

namespace ki.ajax_control_toolkit
  {
  static public class extensions
    {

    static public void ActivateAsAllowed
      (
      this TabContainer tabContainer,
      int indicatedIndex = 0
      )
      {
      var resolvedIndex = indicatedIndex;
      if (indicatedIndex <= 0 || indicatedIndex >= tabContainer.Tabs.Count || !tabContainer.Tabs[indicatedIndex].Enabled)
        {
        resolvedIndex = Enumerable.Range(0,tabContainer.Tabs.Count)
        .Where(i => tabContainer.Tabs[i].Enabled)
        .DefaultIfEmpty(-1)
        .First();
        }
      tabContainer.ActiveTabIndex = resolvedIndex;
      }

    }
  }
