using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000BEA RID: 3050
	public class DrivenPropertyManager
	{
		// Token: 0x06003B03 RID: 15107 RVA: 0x000B405B File Offset: 0x000B225B
		public static void RegisterProperty(Object driver, Object target, string propertyPath)
		{
			DrivenPropertyManager.RegisterPropertyPartial(driver, target, propertyPath);
		}

		// Token: 0x06003B04 RID: 15108 RVA: 0x000B4067 File Offset: 0x000B2267
		public static void TryRegisterProperty(Object driver, Object target, string propertyPath)
		{
			DrivenPropertyManager.TryRegisterPropertyPartial(driver, target, propertyPath);
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x000B4073 File Offset: 0x000B2273
		public static void UnregisterProperty(Object driver, Object target, string propertyPath)
		{
			DrivenPropertyManager.UnregisterPropertyPartial(driver, target, propertyPath);
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x000B407F File Offset: 0x000B227F
		public static void UnregisterProperties(Object driver)
		{
			DrivenPropertyManager.UnregisterPropertiesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(driver));
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x000B40D2 File Offset: 0x000B22D2
		public static void RegisterPropertyPartial(Object driver, Object target, string propertyPath)
		{
			DrivenPropertyManager.RegisterPropertyPartialDelegateField(IL2CPP.Il2CppObjectBaseToPtr(driver), IL2CPP.Il2CppObjectBaseToPtr(target), IL2CPP.ManagedStringToIl2Cpp(propertyPath));
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x000B40F9 File Offset: 0x000B22F9
		public static void TryRegisterPropertyPartial(Object driver, Object target, string propertyPath)
		{
			DrivenPropertyManager.TryRegisterPropertyPartialDelegateField(IL2CPP.Il2CppObjectBaseToPtr(driver), IL2CPP.Il2CppObjectBaseToPtr(target), IL2CPP.ManagedStringToIl2Cpp(propertyPath));
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x000B4120 File Offset: 0x000B2320
		public static void UnregisterPropertyPartial(Object driver, Object target, string propertyPath)
		{
			DrivenPropertyManager.UnregisterPropertyPartialDelegateField(IL2CPP.Il2CppObjectBaseToPtr(driver), IL2CPP.Il2CppObjectBaseToPtr(target), IL2CPP.ManagedStringToIl2Cpp(propertyPath));
		}

		// Token: 0x0400260E RID: 9742
		private static readonly DrivenPropertyManager.UnregisterPropertiesDelegate UnregisterPropertiesDelegateField = IL2CPP.ResolveICall<DrivenPropertyManager.UnregisterPropertiesDelegate>("UnityEngine.DrivenPropertyManager::UnregisterProperties");

		// Token: 0x0400260F RID: 9743
		private static readonly DrivenPropertyManager.RegisterPropertyPartialDelegate RegisterPropertyPartialDelegateField = IL2CPP.ResolveICall<DrivenPropertyManager.RegisterPropertyPartialDelegate>("UnityEngine.DrivenPropertyManager::RegisterPropertyPartial");

		// Token: 0x04002610 RID: 9744
		private static readonly DrivenPropertyManager.TryRegisterPropertyPartialDelegate TryRegisterPropertyPartialDelegateField = IL2CPP.ResolveICall<DrivenPropertyManager.TryRegisterPropertyPartialDelegate>("UnityEngine.DrivenPropertyManager::TryRegisterPropertyPartial");

		// Token: 0x04002611 RID: 9745
		private static readonly DrivenPropertyManager.UnregisterPropertyPartialDelegate UnregisterPropertyPartialDelegateField = IL2CPP.ResolveICall<DrivenPropertyManager.UnregisterPropertyPartialDelegate>("UnityEngine.DrivenPropertyManager::UnregisterPropertyPartial");

		// Token: 0x02000BEB RID: 3051
		// (Invoke) Token: 0x06003B0C RID: 15116
		private delegate void UnregisterPropertiesDelegate(IntPtr driver);

		// Token: 0x02000BEC RID: 3052
		// (Invoke) Token: 0x06003B0E RID: 15118
		private delegate void RegisterPropertyPartialDelegate(IntPtr driver, IntPtr target, IntPtr propertyPath);

		// Token: 0x02000BED RID: 3053
		// (Invoke) Token: 0x06003B10 RID: 15120
		private delegate void TryRegisterPropertyPartialDelegate(IntPtr driver, IntPtr target, IntPtr propertyPath);

		// Token: 0x02000BEE RID: 3054
		// (Invoke) Token: 0x06003B12 RID: 15122
		private delegate void UnregisterPropertyPartialDelegate(IntPtr driver, IntPtr target, IntPtr propertyPath);
	}
}
