using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200038D RID: 909
	public abstract class ImmediateModeElement : VisualElement
	{
		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060030D2 RID: 12498 RVA: 0x00003789 File Offset: 0x00001989
		public bool cullingEnabled
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x00003789 File Offset: 0x00001989
		public void OnGenerateVisualContent(MeshGenerationContext mgc)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x00003789 File Offset: 0x00001989
		public void CallImmediateRepaint()
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
