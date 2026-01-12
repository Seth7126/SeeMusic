using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000388 RID: 904
	public class ContextualMenuManipulator : MouseManipulator
	{
		// Token: 0x060030C1 RID: 12481 RVA: 0x00003789 File Offset: 0x00001989
		public override void RegisterCallbacksOnTarget()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x00003789 File Offset: 0x00001989
		public override void UnregisterCallbacksFromTarget()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x000E47D4 File Offset: 0x000E29D4
		public void OnMouseUpDownEvent(IMouseEvent evt)
		{
			bool flag = base.CanStartManipulation(evt);
			if (flag)
			{
				this.DoDisplayMenu(evt.TryCast<EventBase>());
			}
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x000E47FC File Offset: 0x000E29FC
		public void OnMouseDownEventOSX(MouseDownEvent evt)
		{
			BaseVisualElementPanel elementPanel = base.target.elementPanel;
			bool flag = ((elementPanel != null) ? elementPanel.contextualMenuManager : null) != null;
			if (flag)
			{
				base.target.elementPanel.contextualMenuManager.displayMenuHandledOSX = false;
			}
			bool isDefaultPrevented = evt.isDefaultPrevented;
			if (!isDefaultPrevented)
			{
				this.OnMouseUpDownEvent(evt);
			}
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x000E4858 File Offset: 0x000E2A58
		public void OnMouseUpEventOSX(MouseUpEvent evt)
		{
			BaseVisualElementPanel elementPanel = base.target.elementPanel;
			bool flag = ((elementPanel != null) ? elementPanel.contextualMenuManager : null) != null && base.target.elementPanel.contextualMenuManager.displayMenuHandledOSX;
			if (!flag)
			{
				this.OnMouseUpDownEvent(evt);
			}
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x000E48A8 File Offset: 0x000E2AA8
		public void OnKeyUpEvent(KeyUpEvent evt)
		{
			bool flag = evt.keyCode == KeyCode.Menu;
			if (flag)
			{
				this.DoDisplayMenu(evt);
			}
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x000E48D4 File Offset: 0x000E2AD4
		public void DoDisplayMenu(EventBase evt)
		{
			BaseVisualElementPanel elementPanel = base.target.elementPanel;
			bool flag = ((elementPanel != null) ? elementPanel.contextualMenuManager : null) != null;
			if (flag)
			{
				base.target.elementPanel.contextualMenuManager.DisplayMenu(evt, base.target);
				evt.StopPropagation();
				evt.PreventDefault();
			}
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x00003789 File Offset: 0x00001989
		public void OnContextualMenuEvent(ContextualMenuPopulateEvent evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
