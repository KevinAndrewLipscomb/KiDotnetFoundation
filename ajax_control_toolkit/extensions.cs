using AjaxControlToolkit;
using System.Linq;

namespace ki.ajax_control_toolkit
  {
  static public class extensions
    {

    static public void EnsureTabAvailability
      (
      this TabContainer tabContainer,
      int indicatedIndex
      )
      {
      var tab_is_available = false;
      if ((indicatedIndex >= 0) && (indicatedIndex < tabContainer.Tabs.Count))
        {
        var tab = tabContainer.Tabs[indicatedIndex];
        tab_is_available = tab.Enabled && tab.Visible;
        }
      if (!tab_is_available)
        {
        throw new System.InvalidOperationException("The requested tab is invalid, disabled, or invisible.");
        }
      }

    static public void ActivateAsAllowed
      (
      this TabContainer tabContainer,
      int indicatedIndex
      )
      {
      var resolvedIndex = indicatedIndex;
      if (!tabContainer.Tabs[indicatedIndex].Enabled)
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
