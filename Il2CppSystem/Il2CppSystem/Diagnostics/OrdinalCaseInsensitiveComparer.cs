using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200011F RID: 287
	public class OrdinalCaseInsensitiveComparer : Object
	{
		// Token: 0x060010AD RID: 4269 RVA: 0x00056774 File Offset: 0x00054974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583018, XrefRangeEnd = 583035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Compare(Object a, Object b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrdinalCaseInsensitiveComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000567F4 File Offset: 0x000549F4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OrdinalCaseInsensitiveComparer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OrdinalCaseInsensitiveComparer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrdinalCaseInsensitiveComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00056840 File Offset: 0x00054A40
		// Note: this type is marked as 'beforefieldinit'.
		static OrdinalCaseInsensitiveComparer()
		{
			Il2CppClassPointerStore<OrdinalCaseInsensitiveComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "OrdinalCaseInsensitiveComparer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OrdinalCaseInsensitiveComparer>.NativeClassPtr);
			OrdinalCaseInsensitiveComparer.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrdinalCaseInsensitiveComparer>.NativeClassPtr, "Default");
			OrdinalCaseInsensitiveComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrdinalCaseInsensitiveComparer>.NativeClassPtr, 100665407);
			OrdinalCaseInsensitiveComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrdinalCaseInsensitiveComparer>.NativeClassPtr, 100665408);
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0000257C File Offset: 0x0000077C
		public OrdinalCaseInsensitiveComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x000568AC File Offset: 0x00054AAC
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x000568D7 File Offset: 0x00054AD7
		public unsafe static OrdinalCaseInsensitiveComparer Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OrdinalCaseInsensitiveComparer.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OrdinalCaseInsensitiveComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OrdinalCaseInsensitiveComparer.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04000D1A RID: 3354
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0;

		// Token: 0x04000D1B RID: 3355
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
