using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Function.Internal
{
	// Token: 0x02000048 RID: 72
	public sealed class FunctionSettings : ScriptableObject
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x0000C250 File Offset: 0x0000A450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142673, XrefRangeEnd = 1142678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionSettings.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000C294 File Offset: 0x0000A494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142678, XrefRangeEnd = 1142682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FunctionSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
		// Note: this type is marked as 'beforefieldinit'.
		static FunctionSettings()
		{
			Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Internal", "FunctionSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr);
			FunctionSettings.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr, "accessKey");
			FunctionSettings.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr, "Instance");
			FunctionSettings.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr, 100663416);
			FunctionSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionSettings>.NativeClassPtr, 100663417);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000C360 File Offset: 0x0000A560
		public FunctionSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000C36C File Offset: 0x0000A56C
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000C395 File Offset: 0x0000A595
		public unsafe string accessKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionSettings.NativeFieldInfoPtr_accessKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionSettings.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000C3E7 File Offset: 0x0000A5E7
		public unsafe static FunctionSettings Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FunctionSettings.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FunctionSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FunctionSettings.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
