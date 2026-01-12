using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200005F RID: 95
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x06000484 RID: 1156 RVA: 0x00018DE8 File Offset: 0x00016FE8
	[CallerCount(161)]
	[CachedScanResults(RefRangeStart = 244628, RefRangeEnd = 244789, XrefRangeStart = 244628, XrefRangeEnd = 244789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static uint ComputeStringHash(string s)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x00018E40 File Offset: 0x00017040
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "", "<PrivateImplementationDetails>");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr);
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1D59178A3E2B293760F6FE72820F96FEC4071964A5B9E4BB13F7EA51510A4729 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1D59178A3E2B293760F6FE72820F96FEC4071964A5B9E4BB13F7EA51510A4729");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100663849);
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x00002823 File Offset: 0x00000A23
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06000487 RID: 1159 RVA: 0x00018E98 File Offset: 0x00017098
	// (set) Token: 0x06000488 RID: 1160 RVA: 0x00018EB6 File Offset: 0x000170B6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_127 1D59178A3E2B293760F6FE72820F96FEC4071964A5B9E4BB13F7EA51510A4729
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_127 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1D59178A3E2B293760F6FE72820F96FEC4071964A5B9E4BB13F7EA51510A4729, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1D59178A3E2B293760F6FE72820F96FEC4071964A5B9E4BB13F7EA51510A4729, (void*)(&value));
		}
	}

	// Token: 0x04000321 RID: 801
	private static readonly IntPtr NativeFieldInfoPtr_1D59178A3E2B293760F6FE72820F96FEC4071964A5B9E4BB13F7EA51510A4729;

	// Token: 0x04000322 RID: 802
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x02000060 RID: 96
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=127")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_127
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x00018EC6 File Offset: 0x000170C6
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_127()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_127>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=127");
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00018EDC File Offset: 0x000170DC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_127>.NativeClassPtr, ref this));
		}
	}
}
