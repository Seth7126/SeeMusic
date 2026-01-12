using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x020000BA RID: 186
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x06000BFE RID: 3070 RVA: 0x000376C8 File Offset: 0x000358C8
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

	// Token: 0x06000BFF RID: 3071 RVA: 0x00037720 File Offset: 0x00035920
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "", "<PrivateImplementationDetails>");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100664511);
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x000027A0 File Offset: 0x000009A0
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00037784 File Offset: 0x00035984
	// (set) Token: 0x06000C02 RID: 3074 RVA: 0x000377A2 File Offset: 0x000359A2
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D, (void*)(&value));
		}
	}

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x06000C03 RID: 3075 RVA: 0x000377B4 File Offset: 0x000359B4
	// (set) Token: 0x06000C04 RID: 3076 RVA: 0x000377D2 File Offset: 0x000359D2
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B, (void*)(&value));
		}
	}

	// Token: 0x0400085E RID: 2142
	private static readonly IntPtr NativeFieldInfoPtr_0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D;

	// Token: 0x0400085F RID: 2143
	private static readonly IntPtr NativeFieldInfoPtr_F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B;

	// Token: 0x04000860 RID: 2144
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x020000BB RID: 187
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=12")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_12
	{
		// Token: 0x06000C05 RID: 3077 RVA: 0x000377E2 File Offset: 0x000359E2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_12()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=12");
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x000377F8 File Offset: 0x000359F8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr, ref this));
		}
	}
}
