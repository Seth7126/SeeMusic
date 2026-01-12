using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.LowLevel
{
	// Token: 0x02000761 RID: 1889
	public class PlayerLoop : Object
	{
		// Token: 0x0600282A RID: 10282 RVA: 0x00080708 File Offset: 0x0007E908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840162, RefRangeEnd = 840163, XrefRangeStart = 840159, XrefRangeEnd = 840162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerLoopSystem GetCurrentPlayerLoop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLoop.NativeMethodInfoPtr_GetCurrentPlayerLoop_Public_Static_PlayerLoopSystem_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new PlayerLoopSystem(intPtr);
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x00080744 File Offset: 0x0007E944
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 840175, RefRangeEnd = 840177, XrefRangeStart = 840163, XrefRangeEnd = 840175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPlayerLoop(PlayerLoopSystem loop)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(loop));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLoop.NativeMethodInfoPtr_SetPlayerLoop_Public_Static_Void_PlayerLoopSystem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x00080794 File Offset: 0x0007E994
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 840190, RefRangeEnd = 840192, XrefRangeStart = 840177, XrefRangeEnd = 840190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PlayerLoopSystemToInternal(PlayerLoopSystem sys, ref List<PlayerLoopSystemInternal> internalSys)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sys));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(internalSys);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayerLoop.NativeMethodInfoPtr_PlayerLoopSystemToInternal_Private_Static_Int32_PlayerLoopSystem_byref_List_1_PlayerLoopSystemInternal_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			internalSys = ((intPtr4 == 0) ? null : new List(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0008082C File Offset: 0x0007EA2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 840211, RefRangeEnd = 840213, XrefRangeStart = 840192, XrefRangeEnd = 840211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerLoopSystem InternalToPlayerLoopSystem(Il2CppReferenceArray<PlayerLoopSystemInternal> internalSys, ref int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(internalSys);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLoop.NativeMethodInfoPtr_InternalToPlayerLoopSystem_Private_Static_PlayerLoopSystem_Il2CppReferenceArray_1_PlayerLoopSystemInternal_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new PlayerLoopSystem(intPtr);
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x00080894 File Offset: 0x0007EA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840213, XrefRangeEnd = 840215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<PlayerLoopSystemInternal> GetCurrentPlayerLoopInternal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLoop.NativeMethodInfoPtr_GetCurrentPlayerLoopInternal_Private_Static_Il2CppReferenceArray_1_PlayerLoopSystemInternal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlayerLoopSystemInternal>>(intPtr3) : null;
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000808DC File Offset: 0x0007EADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840215, XrefRangeEnd = 840217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPlayerLoopInternal(Il2CppReferenceArray<PlayerLoopSystemInternal> loop)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(loop);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLoop.NativeMethodInfoPtr_SetPlayerLoopInternal_Private_Static_Void_Il2CppReferenceArray_1_PlayerLoopSystemInternal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x00080928 File Offset: 0x0007EB28
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerLoop()
		{
			Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.LowLevel", "PlayerLoop");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr);
			PlayerLoop.NativeMethodInfoPtr_GetCurrentPlayerLoop_Public_Static_PlayerLoopSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr, 100666266);
			PlayerLoop.NativeMethodInfoPtr_SetPlayerLoop_Public_Static_Void_PlayerLoopSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr, 100666267);
			PlayerLoop.NativeMethodInfoPtr_PlayerLoopSystemToInternal_Private_Static_Int32_PlayerLoopSystem_byref_List_1_PlayerLoopSystemInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr, 100666268);
			PlayerLoop.NativeMethodInfoPtr_InternalToPlayerLoopSystem_Private_Static_PlayerLoopSystem_Il2CppReferenceArray_1_PlayerLoopSystemInternal_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr, 100666269);
			PlayerLoop.NativeMethodInfoPtr_GetCurrentPlayerLoopInternal_Private_Static_Il2CppReferenceArray_1_PlayerLoopSystemInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr, 100666270);
			PlayerLoop.NativeMethodInfoPtr_SetPlayerLoopInternal_Private_Static_Void_Il2CppReferenceArray_1_PlayerLoopSystemInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLoop>.NativeClassPtr, 100666271);
			PlayerLoop.GetDefaultPlayerLoopInternalDelegateField = IL2CPP.ResolveICall<PlayerLoop.GetDefaultPlayerLoopInternalDelegate>("UnityEngine.LowLevel.PlayerLoop::GetDefaultPlayerLoopInternal");
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PlayerLoop(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000809E0 File Offset: 0x0007EBE0
		public static PlayerLoopSystem GetDefaultPlayerLoop()
		{
			Il2CppReferenceArray<PlayerLoopSystemInternal> defaultPlayerLoopInternal = PlayerLoop.GetDefaultPlayerLoopInternal();
			int num = 0;
			return PlayerLoop.InternalToPlayerLoopSystem(defaultPlayerLoopInternal, ref num);
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x00080A04 File Offset: 0x0007EC04
		public static Il2CppReferenceArray<PlayerLoopSystemInternal> GetDefaultPlayerLoopInternal()
		{
			IntPtr intPtr = PlayerLoop.GetDefaultPlayerLoopInternalDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlayerLoopSystemInternal>>(intPtr2) : null;
		}

		// Token: 0x04001827 RID: 6183
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPlayerLoop_Public_Static_PlayerLoopSystem_0;

		// Token: 0x04001828 RID: 6184
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerLoop_Public_Static_Void_PlayerLoopSystem_0;

		// Token: 0x04001829 RID: 6185
		private static readonly IntPtr NativeMethodInfoPtr_PlayerLoopSystemToInternal_Private_Static_Int32_PlayerLoopSystem_byref_List_1_PlayerLoopSystemInternal_0;

		// Token: 0x0400182A RID: 6186
		private static readonly IntPtr NativeMethodInfoPtr_InternalToPlayerLoopSystem_Private_Static_PlayerLoopSystem_Il2CppReferenceArray_1_PlayerLoopSystemInternal_byref_Int32_0;

		// Token: 0x0400182B RID: 6187
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPlayerLoopInternal_Private_Static_Il2CppReferenceArray_1_PlayerLoopSystemInternal_0;

		// Token: 0x0400182C RID: 6188
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerLoopInternal_Private_Static_Void_Il2CppReferenceArray_1_PlayerLoopSystemInternal_0;

		// Token: 0x0400182D RID: 6189
		private static readonly PlayerLoop.GetDefaultPlayerLoopInternalDelegate GetDefaultPlayerLoopInternalDelegateField;

		// Token: 0x02000762 RID: 1890
		// (Invoke) Token: 0x06002835 RID: 10293
		private delegate IntPtr GetDefaultPlayerLoopInternalDelegate();
	}
}
