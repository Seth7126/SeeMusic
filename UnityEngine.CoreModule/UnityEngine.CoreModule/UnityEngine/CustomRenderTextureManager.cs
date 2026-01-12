using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020001C3 RID: 451
	public static class CustomRenderTextureManager : Object
	{
		// Token: 0x060008D4 RID: 2260 RVA: 0x0001CABC File Offset: 0x0001ACBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761335, XrefRangeEnd = 761337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnTextureLoaded_Internal(CustomRenderTexture source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomRenderTextureManager.NativeMethodInfoPtr_InvokeOnTextureLoaded_Internal_Private_Static_Void_CustomRenderTexture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001CB08 File Offset: 0x0001AD08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761337, XrefRangeEnd = 761339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnTextureUnloaded_Internal(CustomRenderTexture source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomRenderTextureManager.NativeMethodInfoPtr_InvokeOnTextureUnloaded_Internal_Private_Static_Void_CustomRenderTexture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001CB54 File Offset: 0x0001AD54
		// Note: this type is marked as 'beforefieldinit'.
		static CustomRenderTextureManager()
		{
			Il2CppClassPointerStore<CustomRenderTextureManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "CustomRenderTextureManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomRenderTextureManager>.NativeClassPtr);
			CustomRenderTextureManager.NativeFieldInfoPtr_textureLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomRenderTextureManager>.NativeClassPtr, "textureLoaded");
			CustomRenderTextureManager.NativeFieldInfoPtr_textureUnloaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomRenderTextureManager>.NativeClassPtr, "textureUnloaded");
			CustomRenderTextureManager.NativeMethodInfoPtr_InvokeOnTextureLoaded_Internal_Private_Static_Void_CustomRenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomRenderTextureManager>.NativeClassPtr, 100663932);
			CustomRenderTextureManager.NativeMethodInfoPtr_InvokeOnTextureUnloaded_Internal_Private_Static_Void_CustomRenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomRenderTextureManager>.NativeClassPtr, 100663933);
			CustomRenderTextureManager.GetAllCustomRenderTexturesDelegateField = IL2CPP.ResolveICall<CustomRenderTextureManager.GetAllCustomRenderTexturesDelegate>("UnityEngine.CustomRenderTextureManager::GetAllCustomRenderTextures");
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x000039F2 File Offset: 0x00001BF2
		public CustomRenderTextureManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0001CBE4 File Offset: 0x0001ADE4
		// (set) Token: 0x060008D9 RID: 2265 RVA: 0x0001CC0F File Offset: 0x0001AE0F
		public unsafe static Action<CustomRenderTexture> textureLoaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CustomRenderTextureManager.NativeFieldInfoPtr_textureLoaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CustomRenderTexture>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CustomRenderTextureManager.NativeFieldInfoPtr_textureLoaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0001CC24 File Offset: 0x0001AE24
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x0001CC4F File Offset: 0x0001AE4F
		public unsafe static Action<CustomRenderTexture> textureUnloaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CustomRenderTextureManager.NativeFieldInfoPtr_textureUnloaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CustomRenderTexture>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CustomRenderTextureManager.NativeFieldInfoPtr_textureUnloaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_textureLoaded(Action<CustomRenderTexture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_textureLoaded(Action<CustomRenderTexture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_textureUnloaded(Action<CustomRenderTexture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_textureUnloaded(Action<CustomRenderTexture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001CC64 File Offset: 0x0001AE64
		public static void GetAllCustomRenderTextures(List<CustomRenderTexture> currentCustomRenderTextures)
		{
			CustomRenderTextureManager.GetAllCustomRenderTexturesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(currentCustomRenderTextures));
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void InvokeTriggerUpdate(CustomRenderTexture crt, int updateCount)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_initializeTriggered(Action<CustomRenderTexture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_initializeTriggered(Action<CustomRenderTexture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void InvokeTriggerInitialize(CustomRenderTexture crt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400059D RID: 1437
		private static readonly IntPtr NativeFieldInfoPtr_textureLoaded;

		// Token: 0x0400059E RID: 1438
		private static readonly IntPtr NativeFieldInfoPtr_textureUnloaded;

		// Token: 0x0400059F RID: 1439
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnTextureLoaded_Internal_Private_Static_Void_CustomRenderTexture_0;

		// Token: 0x040005A0 RID: 1440
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnTextureUnloaded_Internal_Private_Static_Void_CustomRenderTexture_0;

		// Token: 0x040005A1 RID: 1441
		private static readonly CustomRenderTextureManager.GetAllCustomRenderTexturesDelegate GetAllCustomRenderTexturesDelegateField;

		// Token: 0x020001C4 RID: 452
		// (Invoke) Token: 0x060008E6 RID: 2278
		private delegate void GetAllCustomRenderTexturesDelegate(IntPtr currentCustomRenderTextures);
	}
}
