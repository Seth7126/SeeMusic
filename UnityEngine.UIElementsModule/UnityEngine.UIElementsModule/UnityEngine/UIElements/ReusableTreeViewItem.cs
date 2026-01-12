using System;
using Il2CppSystem;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x020003B4 RID: 948
	public class ReusableTreeViewItem : ReusableCollectionItem
	{
		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x00003789 File Offset: 0x00001989
		public override VisualElement rootElement
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onPointerUp(Action<PointerUpEvent> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onPointerUp(Action<PointerUpEvent> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onToggleValueChanged(Action<ChangeEvent<bool>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onToggleValueChanged(Action<ChangeEvent<bool>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06003179 RID: 12665 RVA: 0x00003789 File Offset: 0x00001989
		public float indentWidth
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x000E6644 File Offset: 0x000E4844
		public override void Init(VisualElement item)
		{
			base.Init(item);
			VisualElement visualElement = new VisualElement
			{
				name = UnityEngine.UIElements.Experimental.TreeView.itemUssClassName
			};
			visualElement.AddToClassList(UnityEngine.UIElements.Experimental.TreeView.itemUssClassName);
			this.InitExpandHierarchy(visualElement, item);
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x00003789 File Offset: 0x00001989
		public void InitExpandHierarchy(VisualElement root, VisualElement item)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x00003789 File Offset: 0x00001989
		public override void PreAttachElement()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x00003789 File Offset: 0x00001989
		public override void DetachElement()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x00003789 File Offset: 0x00001989
		public void Indent(int depth)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x00003789 File Offset: 0x00001989
		public void SetExpandedWithoutNotify(bool expanded)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x00003789 File Offset: 0x00001989
		public void SetToggleVisibility(bool visible)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x00003789 File Offset: 0x00001989
		public void OnToggleGeometryChanged(GeometryChangedEvent evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x00003789 File Offset: 0x00001989
		public void UpdateIndentLayout()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x00003789 File Offset: 0x00001989
		public void OnPointerUp(PointerUpEvent evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x00003789 File Offset: 0x00001989
		public void OnToggleValueChanged(ChangeEvent<bool> evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
