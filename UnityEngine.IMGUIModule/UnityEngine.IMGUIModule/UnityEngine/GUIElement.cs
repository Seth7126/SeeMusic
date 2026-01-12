using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000086 RID: 134
	public sealed class GUIElement
	{
		// Token: 0x06000733 RID: 1843 RVA: 0x000204A1 File Offset: 0x0001E6A1
		public static void FeatureRemoved()
		{
			throw new Exception("GUIElement has been removed from Unity.");
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000204B0 File Offset: 0x0001E6B0
		public bool HitTest(Vector3 screenPosition)
		{
			GUIElement.FeatureRemoved();
			return false;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000204CC File Offset: 0x0001E6CC
		public bool HitTest(Vector3 screenPosition, Camera camera)
		{
			GUIElement.FeatureRemoved();
			return false;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000204E8 File Offset: 0x0001E6E8
		public Rect GetScreenRect(Camera camera)
		{
			GUIElement.FeatureRemoved();
			return new Rect(0f, 0f, 0f, 0f);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0002051C File Offset: 0x0001E71C
		public Rect GetScreenRect()
		{
			GUIElement.FeatureRemoved();
			return new Rect(0f, 0f, 0f, 0f);
		}
	}
}
