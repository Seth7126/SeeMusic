using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000BE RID: 190
	public sealed class NullType : CType
	{
		// Token: 0x06000996 RID: 2454 RVA: 0x000396CC File Offset: 0x000378CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974546, XrefRangeEnd = 974547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullType.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x00039718 File Offset: 0x00037918
		public unsafe override bool IsReferenceType
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x00039768 File Offset: 0x00037968
		public unsafe override EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x000397B8 File Offset: 0x000379B8
		public unsafe override ConstValKind ConstValKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00039808 File Offset: 0x00037A08
		// Note: this type is marked as 'beforefieldinit'.
		static NullType()
		{
			Il2CppClassPointerStore<NullType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "NullType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullType>.NativeClassPtr);
			NullType.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullType>.NativeClassPtr, "Instance");
			NullType.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullType>.NativeClassPtr, 100664639);
			NullType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullType>.NativeClassPtr, 100664640);
			NullType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullType>.NativeClassPtr, 100664641);
			NullType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullType>.NativeClassPtr, 100664642);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00038470 File Offset: 0x00036670
		public NullType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0003989C File Offset: 0x00037A9C
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x000398C7 File Offset: 0x00037AC7
		public unsafe static NullType Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullType.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullType.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000A13 RID: 2579
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000A14 RID: 2580
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

		// Token: 0x04000A15 RID: 2581
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0;
	}
}
