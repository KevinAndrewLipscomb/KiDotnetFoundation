// Common base class for "binder" usercontrols -- usercontrols whose sole job is to host a TabContainer
// of child usercontrols, remembering which tab is active (and which child control is currently loaded)
// across postbacks via a Session-persisted parcel. See docs\binder-tab-availability-guard-pattern.md.

using AjaxControlToolkit;
using kix;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ki.web_ui
  {
  public abstract class usercontrol_binder_class : usercontrol_class
    {

    public usercontrol_binder_class Fresh()
      {
      Session.Remove(FullyQualifiedPname);
      return this;
      }

    // / <summary>
    // / The total number of tabs hosted by this binder. Used to size the tab_enablements array.
    // / </summary>
    protected abstract int NumTabs { get; }

    // / <summary>
    // / The PlaceHolder control into which the active tab's child usercontrol is loaded (an auto-generated
    // / designer field).
    // / </summary>
    protected abstract PlaceHolder PlaceHolderContent { get; }

    // / <summary>
    // / The TabContainer control hosted by this binder's markup (an auto-generated designer field).
    // / </summary>
    protected abstract TabContainer TabContainerControl { get; }

    // / <summary>
    // / Load the child usercontrol corresponding to the given tab index into PlaceHolderContent, setting
    // / p.content_id to the id returned by AddIdentifiedControlToPlaceHolder. Pass
    // / instance_context_id_for_freshening unchanged to AddIdentifiedControlToPlaceHolder.
    // / </summary>
    protected abstract void LoadTabControl
      (
      int tab_index,
      string instance_context_id_for_freshening
      );

    // / <summary>
    // / The tab index to select the first time this binder is loaded (i.e. when there is no
    // / Session-persisted parcel yet). Defaults to zero.
    // / </summary>
    protected virtual int DefaultTabIndex => 0;

    // / <summary>
    // / Override to indicate whether this binder's content should be considered already loaded in the user's
    // / browser on this postback. Defaults to IsPostBack. Some binders (e.g. ones hosted inside another binder's
    // / tab) need a more specific check against a Session value recording which sibling control was last active.
    // / </summary>
    protected virtual bool BeLoadedFromPostBack() => IsPostBack;

    // / <summary>
    // / Override to skip an ActiveTabChanged event before the active tab or child control is changed.
    // / </summary>
    protected virtual bool BeTabChangeRequired(int new_tab_index) => true;

    protected virtual void OnParcelRestored() { }

    protected virtual void OnNewParcel() { }

    protected virtual void OnFirstLoad() { }

    protected virtual void InitializeContentControls() { }

    // / <summary>
    // / Override to update binder state immediately before the content id and parcel are saved to Session.
    // / </summary>
    protected virtual void OnBeforeParcelPersist() { }

    // / <summary>
    // / Override to run extra logic when the active tab changes (after the new tab's control has been loaded).
    // / Most binders do not need to override this.
    // / </summary>
    protected virtual void OnTabChanged() { }

    // / <summary>
    // / Override to indicate which tabs are currently unavailable/unauthorized. p.tab_enablements is
    // / pre-populated with true for every tab before this is called, so overrides only need to set false
    // / (or a computed condition) for tabs that are not unconditionally available. Called whenever
    // / p.tab_enablements needs to be (re)established, i.e. on initial (non-postback) load.
    // / </summary>
    protected virtual void SetTabEnablements() { }

    protected struct p_type
      {
      public bool be_loaded;
      public string content_id;
      public object context;
      public bool[] tab_enablements;
      public int tab_index;
      }

    protected struct v_type
      {
      public bool be_routing_via_set_target;
      }

    protected p_type p; // Private Parcel of Page-Pertinent Process-Persistent Parameters -- session state
    protected v_type v; // Volatile instance Variable container -- instance state

    protected override void OnInit(EventArgs e)
      {
      // Required for Designer support
      WireUpEventHandlers();
      base.OnInit(e);
      InitializeContentControls();
      var be_restored_parcel = Session[FullyQualifiedPname] is p_type;
      if (be_restored_parcel)
        {
        p = (p_type)(Session[FullyQualifiedPname]);
        p.be_loaded = BeLoadedFromPostBack();
        OnParcelRestored();
        }
      else
        {
        p.be_loaded = false;
        //
        p.tab_enablements = Enumerable.Repeat(true,NumTabs).ToArray();
        OnNewParcel();
        p.tab_index = DefaultTabIndex;
        //
        SetTabEnablements();
        }
      //
      // Dynamic controls must be re-added on each postback.
      //
      EnsureAuthorizedTab();
      LoadTabControl
        (
        tab_index:p.tab_index,
        instance_context_id_for_freshening:(be_restored_parcel ? k.EMPTY : InstanceId())
        );
      }

    protected override void OnPreRender(EventArgs e)
      {
      var tab_container = TabContainerControl;
      if ((p.tab_index >= 0) && (p.tab_index < tab_container.Tabs.Count) && (tab_container.ActiveTabIndex != p.tab_index))
        {
        tab_container.ActiveTabIndex = p.tab_index;
        }
      EnsureTabViewability();
      base.OnPreRender(e);
      }

    protected void EnsureAuthorizedTab()
      {
      if (!BeTabAuthorized(p.tab_index))
        {
        if (v.be_routing_via_set_target)
          {
          throw new Exception("The requested tab is invalid, invisible, or not authorized for this user.");
          }
        p.tab_index = FirstAvailableTabIndex();
        }
      }

    private string FullyQualifiedPname => $"{InstanceId()}.p";

    private bool BeTabAuthorized(int indicated_tab_index)
      {
      var result = false;
      if ((indicated_tab_index >= 0) && (indicated_tab_index < p.tab_enablements.Length))
        {
        result = p.tab_enablements[indicated_tab_index];
        }
      return result;
      }

    private void binder_usercontrol_class_Load(object sender, EventArgs e)
      {
      if (!p.be_loaded)
        {
        OnFirstLoad();
        p.be_loaded = true;
        }
      }

    private void binder_usercontrol_class_PreRender(object sender, EventArgs e)
      {
      OnBeforeParcelPersist();
      //
      // Indicate to children which content control was active on this pass, so that on subsequent passes a child can detect whether or
      // not it is already loaded in the user's browser.
      //
      SessionSet(PlaceHolderContent.ClientID,p.content_id);
      SessionSet(FullyQualifiedPname,p);
      }

    private void EnsureTabViewability()
      {
      var tab_container = TabContainerControl;
      var indicated_index = p.tab_index;
      var tab_is_viewable = false;
      if ((indicated_index >= 0) && (indicated_index < tab_container.Tabs.Count))
        {
        var tab = tab_container.Tabs[indicated_index];
        tab_is_viewable = tab.Enabled && tab.Visible;
        }
      if (!tab_is_viewable)
        {
        throw new InvalidOperationException("The requested tab is invalid, disabled, or invisible.");
        }
      }

    private int FirstAvailableTabIndex()
      {
      var result = Array.IndexOf(p.tab_enablements,true);
      if (result < 0)
        {
        throw new Exception("No tab is available or authorized for this user.");
        }
      return result;
      }

    private void WireUpEventHandlers()
      {
      TabContainerControl.ActiveTabChanged += TabContainer_control_ActiveTabChanged;
      Load += binder_usercontrol_class_Load;
      PreRender += binder_usercontrol_class_PreRender;
      }

    private void TabContainer_control_ActiveTabChanged(object sender, EventArgs e)
      {
      var new_tab_index = TabContainerControl.ActiveTabIndex;
      if (BeTabChangeRequired(new_tab_index))
        {
        p.tab_index = new_tab_index;
        PlaceHolderContent.Controls.Clear();
        EnsureAuthorizedTab();
        LoadTabControl(p.tab_index,InstanceId());
        OnTabChanged();
        }
      }

    } // end binder_usercontrol_class
  }
