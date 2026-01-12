using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D1 RID: 209
	public sealed class VoidType : CType
	{
		// Token: 0x06000A9A RID: 2714 RVA: 0x0003F45C File Offset: 0x0003D65C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975659, XrefRangeEnd = 975660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VoidType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoidType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoidType.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0003F4A8 File Offset: 0x0003D6A8
		[CallerCount(0)]
		public unsafe override bool IsPredefType(PredefinedType pt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoidType.NativeMethodInfoPtr_IsPredefType_Public_Virtual_Boolean_PredefinedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0003F50C File Offset: 0x0003D70C
		// Note: this type is marked as 'beforefieldinit'.
		static VoidType()
		{
			Il2CppClassPointerStore<VoidType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "VoidType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoidType>.NativeClassPtr);
			VoidType.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoidType>.NativeClassPtr, "Instance");
			VoidType.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoidType>.NativeClassPtr, 100664804);
			VoidType.NativeMethodInfoPtr_IsPredefType_Public_Virtual_Boolean_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoidType>.NativeClassPtr, 100664805);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00038470 File Offset: 0x00036670
		public VoidType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0003F578 File Offset: 0x0003D778
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x0003F5A3 File Offset: 0x0003D7A3
		public unsafe static VoidType Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VoidType.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoidType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VoidType.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr_IsPredefType_Public_Virtual_Boolean_PredefinedType_0;
	}
}
