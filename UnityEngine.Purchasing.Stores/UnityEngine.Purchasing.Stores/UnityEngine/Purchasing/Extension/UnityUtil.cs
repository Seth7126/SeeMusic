using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x020000CA RID: 202
	public class UnityUtil : MonoBehaviour
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x00023EC8 File Offset: 0x000220C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069359, XrefRangeEnd = 1069390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppArrayBase<T> GetAnyComponentsOfType<T>() where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.MethodInfoStoreGeneric_GetAnyComponentsOfType_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00023F14 File Offset: 0x00022114
		public unsafe virtual DateTime currentTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069390, XrefRangeEnd = 1069394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_currentTime_Public_Virtual_Final_New_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00023F64 File Offset: 0x00022164
		public unsafe virtual string persistentDataPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_persistentDataPath_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00023FB0 File Offset: 0x000221B0
		public unsafe virtual string deviceUniqueIdentifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069394, XrefRangeEnd = 1069395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_deviceUniqueIdentifier_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00023FFC File Offset: 0x000221FC
		public unsafe virtual string unityVersion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069395, XrefRangeEnd = 1069396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_unityVersion_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00024048 File Offset: 0x00022248
		public unsafe virtual string cloudProjectId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069396, XrefRangeEnd = 1069397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_cloudProjectId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00024094 File Offset: 0x00022294
		public unsafe virtual string userId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069397, XrefRangeEnd = 1069402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_userId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x000240E0 File Offset: 0x000222E0
		public unsafe virtual string gameVersion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069402, XrefRangeEnd = 1069403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_gameVersion_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0002412C File Offset: 0x0002232C
		public unsafe virtual ulong sessionId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069403, XrefRangeEnd = 1069409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_sessionId_Public_Virtual_Final_New_get_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0002417C File Offset: 0x0002237C
		public unsafe virtual RuntimePlatform platform
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 345143, RefRangeEnd = 345162, XrefRangeStart = 345143, XrefRangeEnd = 345162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_platform_Public_Virtual_Final_New_get_RuntimePlatform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x000241CC File Offset: 0x000223CC
		public unsafe virtual bool isEditor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069409, XrefRangeEnd = 1069410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_isEditor_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0002421C File Offset: 0x0002241C
		public unsafe virtual string deviceModel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069410, XrefRangeEnd = 1069411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_deviceModel_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00024268 File Offset: 0x00022468
		public unsafe virtual string deviceName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069411, XrefRangeEnd = 1069412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_deviceName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x000242B4 File Offset: 0x000224B4
		public unsafe virtual DeviceType deviceType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069412, XrefRangeEnd = 1069413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_deviceType_Public_Virtual_Final_New_get_DeviceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00024304 File Offset: 0x00022504
		public unsafe virtual string operatingSystem
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069413, XrefRangeEnd = 1069414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_operatingSystem_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00024350 File Offset: 0x00022550
		public unsafe virtual int screenWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069414, XrefRangeEnd = 1069415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_screenWidth_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000243A0 File Offset: 0x000225A0
		public unsafe virtual int screenHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069415, XrefRangeEnd = 1069416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_screenHeight_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x000243F0 File Offset: 0x000225F0
		public unsafe virtual float screenDpi
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069416, XrefRangeEnd = 1069417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_screenDpi_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00024440 File Offset: 0x00022640
		public unsafe virtual string screenOrientation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069417, XrefRangeEnd = 1069421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_get_screenOrientation_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0002448C File Offset: 0x0002268C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Uniject_IUtil_InitiateCoroutine(IEnumerator start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_Uniject_IUtil_InitiateCoroutine_Private_Virtual_Final_New_Object_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x000244FC File Offset: 0x000226FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069421, XrefRangeEnd = 1069427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Uniject_IUtil_InitiateCoroutine(IEnumerator start, int delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_Uniject_IUtil_InitiateCoroutine_Private_Virtual_Final_New_Void_IEnumerator_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00024568 File Offset: 0x00022768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069427, XrefRangeEnd = 1069443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RunOnMainThread(Action runnable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(runnable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_RunOnMainThread_Public_Virtual_Final_New_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000245C4 File Offset: 0x000227C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069443, XrefRangeEnd = 1069447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetWaitForSeconds(int seconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_GetWaitForSeconds_Public_Virtual_Final_New_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0002462C File Offset: 0x0002282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069447, XrefRangeEnd = 1069452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00024670 File Offset: 0x00022870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069452, XrefRangeEnd = 1069461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T FindInstanceOfType<T>() where T : MonoBehaviour
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.MethodInfoStoreGeneric_FindInstanceOfType_Public_Static_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000246B0 File Offset: 0x000228B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069461, XrefRangeEnd = 1069474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T LoadResourceInstanceOfType<T>() where T : MonoBehaviour
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.MethodInfoStoreGeneric_LoadResourceInstanceOfType_Public_Static_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x000246F0 File Offset: 0x000228F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069474, XrefRangeEnd = 1069483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PcPlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_PcPlatform_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00024734 File Offset: 0x00022934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069483, XrefRangeEnd = 1069489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator DelayedCoroutine(IEnumerator coroutine, int delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(coroutine);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_DelayedCoroutine_Private_IEnumerator_IEnumerator_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x000247B4 File Offset: 0x000229B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069489, XrefRangeEnd = 1069522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000247F8 File Offset: 0x000229F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069522, XrefRangeEnd = 1069526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddPauseListener(Action<bool> runnable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(runnable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_AddPauseListener_Public_Virtual_Final_New_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00024854 File Offset: 0x00022A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069526, XrefRangeEnd = 1069540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationPause(bool paused)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref paused;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_OnApplicationPause_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000248A8 File Offset: 0x00022AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069540, XrefRangeEnd = 1069541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsClassOrSubclass(Type potentialBase, Type potentialDescendant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(potentialBase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(potentialDescendant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr_IsClassOrSubclass_Public_Virtual_Final_New_Boolean_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00024928 File Offset: 0x00022B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069541, XrefRangeEnd = 1069550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityUtil()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00024974 File Offset: 0x00022B74
		// Note: this type is marked as 'beforefieldinit'.
		static UnityUtil()
		{
			Il2CppClassPointerStore<UnityUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Extension", "UnityUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr);
			UnityUtil.NativeFieldInfoPtr_s_Callbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, "s_Callbacks");
			UnityUtil.NativeFieldInfoPtr_s_CallbacksPending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, "s_CallbacksPending");
			UnityUtil.NativeFieldInfoPtr_s_PcControlledPlatforms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, "s_PcControlledPlatforms");
			UnityUtil.NativeFieldInfoPtr_pauseListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, "pauseListeners");
			UnityUtil.NativeMethodInfoPtr_GetAnyComponentsOfType_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664010);
			UnityUtil.NativeMethodInfoPtr_get_currentTime_Public_Virtual_Final_New_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664011);
			UnityUtil.NativeMethodInfoPtr_get_persistentDataPath_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664012);
			UnityUtil.NativeMethodInfoPtr_get_deviceUniqueIdentifier_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664013);
			UnityUtil.NativeMethodInfoPtr_get_unityVersion_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664014);
			UnityUtil.NativeMethodInfoPtr_get_cloudProjectId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664015);
			UnityUtil.NativeMethodInfoPtr_get_userId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664016);
			UnityUtil.NativeMethodInfoPtr_get_gameVersion_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664017);
			UnityUtil.NativeMethodInfoPtr_get_sessionId_Public_Virtual_Final_New_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664018);
			UnityUtil.NativeMethodInfoPtr_get_platform_Public_Virtual_Final_New_get_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664019);
			UnityUtil.NativeMethodInfoPtr_get_isEditor_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664020);
			UnityUtil.NativeMethodInfoPtr_get_deviceModel_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664021);
			UnityUtil.NativeMethodInfoPtr_get_deviceName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664022);
			UnityUtil.NativeMethodInfoPtr_get_deviceType_Public_Virtual_Final_New_get_DeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664023);
			UnityUtil.NativeMethodInfoPtr_get_operatingSystem_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664024);
			UnityUtil.NativeMethodInfoPtr_get_screenWidth_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664025);
			UnityUtil.NativeMethodInfoPtr_get_screenHeight_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664026);
			UnityUtil.NativeMethodInfoPtr_get_screenDpi_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664027);
			UnityUtil.NativeMethodInfoPtr_get_screenOrientation_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664028);
			UnityUtil.NativeMethodInfoPtr_Uniject_IUtil_InitiateCoroutine_Private_Virtual_Final_New_Object_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664029);
			UnityUtil.NativeMethodInfoPtr_Uniject_IUtil_InitiateCoroutine_Private_Virtual_Final_New_Void_IEnumerator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664030);
			UnityUtil.NativeMethodInfoPtr_RunOnMainThread_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664031);
			UnityUtil.NativeMethodInfoPtr_GetWaitForSeconds_Public_Virtual_Final_New_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664032);
			UnityUtil.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664033);
			UnityUtil.NativeMethodInfoPtr_FindInstanceOfType_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664034);
			UnityUtil.NativeMethodInfoPtr_LoadResourceInstanceOfType_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664035);
			UnityUtil.NativeMethodInfoPtr_PcPlatform_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664036);
			UnityUtil.NativeMethodInfoPtr_DelayedCoroutine_Private_IEnumerator_IEnumerator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664037);
			UnityUtil.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664038);
			UnityUtil.NativeMethodInfoPtr_AddPauseListener_Public_Virtual_Final_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664039);
			UnityUtil.NativeMethodInfoPtr_OnApplicationPause_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664040);
			UnityUtil.NativeMethodInfoPtr_IsClassOrSubclass_Public_Virtual_Final_New_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664041);
			UnityUtil.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, 100664042);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001B078 File Offset: 0x00019278
		public UnityUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x00024C88 File Offset: 0x00022E88
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x00024CB3 File Offset: 0x00022EB3
		public unsafe static List<Action> s_Callbacks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityUtil.NativeFieldInfoPtr_s_Callbacks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Action>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityUtil.NativeFieldInfoPtr_s_Callbacks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00024CC8 File Offset: 0x00022EC8
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x00024CE6 File Offset: 0x00022EE6
		public unsafe static bool s_CallbacksPending
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(UnityUtil.NativeFieldInfoPtr_s_CallbacksPending, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityUtil.NativeFieldInfoPtr_s_CallbacksPending, (void*)(&value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x00024CF8 File Offset: 0x00022EF8
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x00024D23 File Offset: 0x00022F23
		public unsafe static List<RuntimePlatform> s_PcControlledPlatforms
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityUtil.NativeFieldInfoPtr_s_PcControlledPlatforms, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuntimePlatform>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityUtil.NativeFieldInfoPtr_s_PcControlledPlatforms, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x00024D38 File Offset: 0x00022F38
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x00024D6C File Offset: 0x00022F6C
		public unsafe List<Action<bool>> pauseListeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil.NativeFieldInfoPtr_pauseListeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Action<bool>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil.NativeFieldInfoPtr_pauseListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_s_Callbacks;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr_s_CallbacksPending;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr_s_PcControlledPlatforms;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_pauseListeners;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_GetAnyComponentsOfType_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_get_currentTime_Public_Virtual_Final_New_get_DateTime_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_get_persistentDataPath_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceUniqueIdentifier_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_get_unityVersion_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_get_cloudProjectId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_get_userId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_get_gameVersion_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_get_sessionId_Public_Virtual_Final_New_get_UInt64_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_get_platform_Public_Virtual_Final_New_get_RuntimePlatform_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_get_isEditor_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceModel_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceType_Public_Virtual_Final_New_get_DeviceType_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_get_operatingSystem_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_get_screenWidth_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_get_screenHeight_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_get_screenDpi_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_get_screenOrientation_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_Uniject_IUtil_InitiateCoroutine_Private_Virtual_Final_New_Object_IEnumerator_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_Uniject_IUtil_InitiateCoroutine_Private_Virtual_Final_New_Void_IEnumerator_Int32_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_RunOnMainThread_Public_Virtual_Final_New_Void_Action_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_GetWaitForSeconds_Public_Virtual_Final_New_Object_Int32_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_FindInstanceOfType_Public_Static_T_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_LoadResourceInstanceOfType_Public_Static_T_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_PcPlatform_Public_Static_Boolean_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_DelayedCoroutine_Private_IEnumerator_IEnumerator_Int32_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_AddPauseListener_Public_Virtual_Final_New_Void_Action_1_Boolean_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Public_Void_Boolean_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_IsClassOrSubclass_Public_Virtual_Final_New_Boolean_Type_Type_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000CB RID: 203
		[ObfuscatedName("UnityEngine.Purchasing.Extension.UnityUtil/<DelayedCoroutine>d__48")]
		public sealed class _DelayedCoroutine_d__48 : Object
		{
			// Token: 0x060007DF RID: 2015 RVA: 0x00024D94 File Offset: 0x00022F94
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DelayedCoroutine_d__48(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007E0 RID: 2016 RVA: 0x00024DF4 File Offset: 0x00022FF4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007E1 RID: 2017 RVA: 0x00024E38 File Offset: 0x00023038
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069348, XrefRangeEnd = 1069353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00024E88 File Offset: 0x00023088
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060007E3 RID: 2019 RVA: 0x00024EE0 File Offset: 0x000230E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069353, XrefRangeEnd = 1069359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000200 RID: 512
			// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00024F24 File Offset: 0x00023124
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060007E5 RID: 2021 RVA: 0x00024F7C File Offset: 0x0002317C
			// Note: this type is marked as 'beforefieldinit'.
			static _DelayedCoroutine_d__48()
			{
				Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityUtil>.NativeClassPtr, "<DelayedCoroutine>d__48");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr);
				UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, "<>1__state");
				UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, "<>2__current");
				UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, "delay");
				UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Public_UnityUtil_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, "<>4__this");
				UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_coroutine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, "coroutine");
				UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, 100664044);
				UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, 100664045);
				UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, 100664046);
				UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, 100664047);
				UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, 100664048);
				UnityUtil._DelayedCoroutine_d__48.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityUtil._DelayedCoroutine_d__48>.NativeClassPtr, 100664049);
			}

			// Token: 0x060007E6 RID: 2022 RVA: 0x00002510 File Offset: 0x00000710
			public _DelayedCoroutine_d__48(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001FA RID: 506
			// (get) Token: 0x060007E7 RID: 2023 RVA: 0x00025084 File Offset: 0x00023284
			// (set) Token: 0x060007E8 RID: 2024 RVA: 0x000250AC File Offset: 0x000232AC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000250D0 File Offset: 0x000232D0
			// (set) Token: 0x060007EA RID: 2026 RVA: 0x00025104 File Offset: 0x00023304
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FC RID: 508
			// (get) Token: 0x060007EB RID: 2027 RVA: 0x0002512C File Offset: 0x0002332C
			// (set) Token: 0x060007EC RID: 2028 RVA: 0x00025154 File Offset: 0x00023354
			public unsafe int delay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_delay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_delay)) = value;
				}
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x060007ED RID: 2029 RVA: 0x00025178 File Offset: 0x00023378
			// (set) Token: 0x060007EE RID: 2030 RVA: 0x000251AC File Offset: 0x000233AC
			public unsafe UnityUtil field_Public_UnityUtil_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Public_UnityUtil_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityUtil>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_field_Public_UnityUtil_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x060007EF RID: 2031 RVA: 0x000251D4 File Offset: 0x000233D4
			// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00025208 File Offset: 0x00023408
			public unsafe IEnumerator coroutine
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_coroutine);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityUtil._DelayedCoroutine_d__48.NativeFieldInfoPtr_coroutine), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400051B RID: 1307
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400051C RID: 1308
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400051D RID: 1309
			private static readonly IntPtr NativeFieldInfoPtr_delay;

			// Token: 0x0400051E RID: 1310
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityUtil_0;

			// Token: 0x0400051F RID: 1311
			private static readonly IntPtr NativeFieldInfoPtr_coroutine;

			// Token: 0x04000520 RID: 1312
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000521 RID: 1313
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000522 RID: 1314
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000523 RID: 1315
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000524 RID: 1316
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000525 RID: 1317
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020000CC RID: 204
		private sealed class MethodInfoStoreGeneric_GetAnyComponentsOfType_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000526 RID: 1318
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnityUtil.NativeMethodInfoPtr_GetAnyComponentsOfType_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<UnityUtil>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CD RID: 205
		private sealed class MethodInfoStoreGeneric_FindInstanceOfType_Public_Static_T_0<T>
		{
			// Token: 0x04000527 RID: 1319
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnityUtil.NativeMethodInfoPtr_FindInstanceOfType_Public_Static_T_0, Il2CppClassPointerStore<UnityUtil>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CE RID: 206
		private sealed class MethodInfoStoreGeneric_LoadResourceInstanceOfType_Public_Static_T_0<T>
		{
			// Token: 0x04000528 RID: 1320
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnityUtil.NativeMethodInfoPtr_LoadResourceInstanceOfType_Public_Static_T_0, Il2CppClassPointerStore<UnityUtil>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
