using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000BD RID: 189
	public sealed class MethodGroupType : CType
	{
		// Token: 0x06000991 RID: 2449 RVA: 0x000395E8 File Offset: 0x000377E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974545, XrefRangeEnd = 974546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodGroupType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodGroupType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodGroupType.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00039634 File Offset: 0x00037834
		// Note: this type is marked as 'beforefieldinit'.
		static MethodGroupType()
		{
			Il2CppClassPointerStore<MethodGroupType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethodGroupType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethodGroupType>.NativeClassPtr);
			MethodGroupType.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodGroupType>.NativeClassPtr, "Instance");
			MethodGroupType.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodGroupType>.NativeClassPtr, 100664637);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00038470 File Offset: 0x00036670
		public MethodGroupType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0003968C File Offset: 0x0003788C
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x000396B7 File Offset: 0x000378B7
		public unsafe static MethodGroupType Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MethodGroupType.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodGroupType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MethodGroupType.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
	}
}
