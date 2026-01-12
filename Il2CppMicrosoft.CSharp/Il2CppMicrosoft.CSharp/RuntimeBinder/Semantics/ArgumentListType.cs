using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000BB RID: 187
	public sealed class ArgumentListType : CType
	{
		// Token: 0x06000978 RID: 2424 RVA: 0x00038E94 File Offset: 0x00037094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974531, XrefRangeEnd = 974532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArgumentListType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArgumentListType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgumentListType.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00038EE0 File Offset: 0x000370E0
		// Note: this type is marked as 'beforefieldinit'.
		static ArgumentListType()
		{
			Il2CppClassPointerStore<ArgumentListType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ArgumentListType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArgumentListType>.NativeClassPtr);
			ArgumentListType.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgumentListType>.NativeClassPtr, "Instance");
			ArgumentListType.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgumentListType>.NativeClassPtr, 100664623);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00038470 File Offset: 0x00036670
		public ArgumentListType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x00038F38 File Offset: 0x00037138
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x00038F63 File Offset: 0x00037163
		public unsafe static ArgumentListType Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ArgumentListType.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArgumentListType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ArgumentListType.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
	}
}
