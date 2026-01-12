using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000144 RID: 324
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x0600149F RID: 5279 RVA: 0x0005EC5C File Offset: 0x0005CE5C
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

	// Token: 0x060014A0 RID: 5280 RVA: 0x0005ECB4 File Offset: 0x0005CEB4
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "<PrivateImplementationDetails>");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_41F1564F7396603F9563E595C53F699098E16F02392763F88912E28A8E3D58FD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "41F1564F7396603F9563E595C53F699098E16F02392763F88912E28A8E3D58FD");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9628E545ED3AC074E5A6CBF542A642B62482FBFCA9B4CB3EA4743A1874256E37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9628E545ED3AC074E5A6CBF542A642B62482FBFCA9B4CB3EA4743A1874256E37");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A989E4C2B19D0E52B608057D003B99B998F789A6D456146BC4691053BD6471D6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "A989E4C2B19D0E52B608057D003B99B998F789A6D456146BC4691053BD6471D6");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100665578);
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x000024BB File Offset: 0x000006BB
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x060014A2 RID: 5282 RVA: 0x0005ED2C File Offset: 0x0005CF2C
	// (set) Token: 0x060014A3 RID: 5283 RVA: 0x0005ED4A File Offset: 0x0005CF4A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 41F1564F7396603F9563E595C53F699098E16F02392763F88912E28A8E3D58FD
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_41F1564F7396603F9563E595C53F699098E16F02392763F88912E28A8E3D58FD, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_41F1564F7396603F9563E595C53F699098E16F02392763F88912E28A8E3D58FD, (void*)(&value));
		}
	}

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x060014A4 RID: 5284 RVA: 0x0005ED5C File Offset: 0x0005CF5C
	// (set) Token: 0x060014A5 RID: 5285 RVA: 0x0005ED7A File Offset: 0x0005CF7A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 9628E545ED3AC074E5A6CBF542A642B62482FBFCA9B4CB3EA4743A1874256E37
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9628E545ED3AC074E5A6CBF542A642B62482FBFCA9B4CB3EA4743A1874256E37, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9628E545ED3AC074E5A6CBF542A642B62482FBFCA9B4CB3EA4743A1874256E37, (void*)(&value));
		}
	}

	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x060014A6 RID: 5286 RVA: 0x0005ED8C File Offset: 0x0005CF8C
	// (set) Token: 0x060014A7 RID: 5287 RVA: 0x0005EDAA File Offset: 0x0005CFAA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 A989E4C2B19D0E52B608057D003B99B998F789A6D456146BC4691053BD6471D6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A989E4C2B19D0E52B608057D003B99B998F789A6D456146BC4691053BD6471D6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A989E4C2B19D0E52B608057D003B99B998F789A6D456146BC4691053BD6471D6, (void*)(&value));
		}
	}

	// Token: 0x0400103E RID: 4158
	private static readonly IntPtr NativeFieldInfoPtr_41F1564F7396603F9563E595C53F699098E16F02392763F88912E28A8E3D58FD;

	// Token: 0x0400103F RID: 4159
	private static readonly IntPtr NativeFieldInfoPtr_9628E545ED3AC074E5A6CBF542A642B62482FBFCA9B4CB3EA4743A1874256E37;

	// Token: 0x04001040 RID: 4160
	private static readonly IntPtr NativeFieldInfoPtr_A989E4C2B19D0E52B608057D003B99B998F789A6D456146BC4691053BD6471D6;

	// Token: 0x04001041 RID: 4161
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x02000145 RID: 325
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=6")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_6
	{
		// Token: 0x060014A8 RID: 5288 RVA: 0x0005EDBA File Offset: 0x0005CFBA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_6()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=6");
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0005EDD0 File Offset: 0x0005CFD0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000146 RID: 326
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=64")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_64
	{
		// Token: 0x060014AA RID: 5290 RVA: 0x0005EDE2 File Offset: 0x0005CFE2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_64()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=64");
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x0005EDF8 File Offset: 0x0005CFF8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr, ref this));
		}
	}
}
