using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200039C RID: 924
	public static class RuntimePanelUtils
	{
		// Token: 0x060030F0 RID: 12528 RVA: 0x000E4AD0 File Offset: 0x000E2CD0
		public static Vector2 ScreenToPanel(IPanel panel, Vector2 screenPosition)
		{
			return panel.Cast<BaseRuntimePanel>().ScreenToPanel(screenPosition);
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x000E4AF0 File Offset: 0x000E2CF0
		public static Vector2 CameraTransformWorldToPanel(IPanel panel, Vector3 worldPosition, Camera camera)
		{
			Vector2 vector = camera.WorldToScreenPoint(worldPosition);
			vector.y = (float)Screen.height - vector.y;
			return panel.Cast<BaseRuntimePanel>().ScreenToPanel(vector);
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x000E4B30 File Offset: 0x000E2D30
		public static Rect CameraTransformWorldToPanelRect(IPanel panel, Vector3 worldPosition, Vector2 worldSize, Camera camera)
		{
			worldSize.y = -worldSize.y;
			Vector2 vector = RuntimePanelUtils.CameraTransformWorldToPanel(panel, worldPosition, camera);
			Vector3 vector2 = worldPosition + camera.worldToCameraMatrix.MultiplyVector(worldSize);
			Vector2 vector3 = RuntimePanelUtils.CameraTransformWorldToPanel(panel, vector2, camera);
			return new Rect(vector, vector3 - vector);
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x000E4B8C File Offset: 0x000E2D8C
		public static void ResetDynamicAtlas(IPanel panel)
		{
			BaseVisualElementPanel baseVisualElementPanel = panel.TryCast<BaseVisualElementPanel>();
			bool flag = baseVisualElementPanel == null;
			if (!flag)
			{
				DynamicAtlas dynamicAtlas = baseVisualElementPanel.atlas.TryCast<DynamicAtlas>();
				if (dynamicAtlas != null)
				{
					dynamicAtlas.Reset();
				}
			}
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x000E4BC4 File Offset: 0x000E2DC4
		public static void SetTextureDirty(IPanel panel, Texture2D texture)
		{
			BaseVisualElementPanel baseVisualElementPanel = panel.TryCast<BaseVisualElementPanel>();
			bool flag = baseVisualElementPanel == null;
			if (!flag)
			{
				DynamicAtlas dynamicAtlas = baseVisualElementPanel.atlas.TryCast<DynamicAtlas>();
				if (dynamicAtlas != null)
				{
					dynamicAtlas.SetDirty(texture);
				}
			}
		}
	}
}
