using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000CD RID: 205
	public static class RaycasterManager : Object
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x00043A0C File Offset: 0x00041C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007565, XrefRangeEnd = 1007578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddRaycaster(BaseRaycaster baseRaycaster)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseRaycaster);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycasterManager.NativeMethodInfoPtr_AddRaycaster_Public_Static_Void_BaseRaycaster_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00043A58 File Offset: 0x00041C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007578, XrefRangeEnd = 1007582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<BaseRaycaster> GetRaycasters()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycasterManager.NativeMethodInfoPtr_GetRaycasters_Public_Static_List_1_BaseRaycaster_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<BaseRaycaster>>(intPtr3) : null;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00043AA0 File Offset: 0x00041CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007582, XrefRangeEnd = 1007595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveRaycasters(BaseRaycaster baseRaycaster)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseRaycaster);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycasterManager.NativeMethodInfoPtr_RemoveRaycasters_Public_Static_Void_BaseRaycaster_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00043AEC File Offset: 0x00041CEC
		// Note: this type is marked as 'beforefieldinit'.
		static RaycasterManager()
		{
			Il2CppClassPointerStore<RaycasterManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "RaycasterManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RaycasterManager>.NativeClassPtr);
			RaycasterManager.NativeFieldInfoPtr_s_Raycasters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycasterManager>.NativeClassPtr, "s_Raycasters");
			RaycasterManager.NativeMethodInfoPtr_AddRaycaster_Public_Static_Void_BaseRaycaster_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycasterManager>.NativeClassPtr, 100665126);
			RaycasterManager.NativeMethodInfoPtr_GetRaycasters_Public_Static_List_1_BaseRaycaster_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycasterManager>.NativeClassPtr, 100665127);
			RaycasterManager.NativeMethodInfoPtr_RemoveRaycasters_Public_Static_Void_BaseRaycaster_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycasterManager>.NativeClassPtr, 100665128);
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x000025B8 File Offset: 0x000007B8
		public RaycasterManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00043B6C File Offset: 0x00041D6C
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00043B97 File Offset: 0x00041D97
		public unsafe static List<BaseRaycaster> s_Raycasters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RaycasterManager.NativeFieldInfoPtr_s_Raycasters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BaseRaycaster>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RaycasterManager.NativeFieldInfoPtr_s_Raycasters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeFieldInfoPtr_s_Raycasters;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeMethodInfoPtr_AddRaycaster_Public_Static_Void_BaseRaycaster_0;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeMethodInfoPtr_GetRaycasters_Public_Static_List_1_BaseRaycaster_0;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeMethodInfoPtr_RemoveRaycasters_Public_Static_Void_BaseRaycaster_0;
	}
}
