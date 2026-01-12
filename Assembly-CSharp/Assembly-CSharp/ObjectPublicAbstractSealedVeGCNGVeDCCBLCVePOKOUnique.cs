using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Numerics;

// Token: 0x02000145 RID: 325
[ObfuscatedName("DDKKHPLJKDB")]
public static class ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique : Object
{
	// Token: 0x06003E32 RID: 15922 RVA: 0x0014F0B4 File Offset: 0x0014D2B4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 150974, RefRangeEnd = 150975, XrefRangeStart = 150897, XrefRangeEnd = 150974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Vector3_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_PDM_0(Vector3 param_0, out Vector4 param_1, out Vector4 param_2, out Vector4 param_3, out Vector4 param_4, out Vector4 param_5, out Vector4 param_6)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_2;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_3;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_4;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_5;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Vector3_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E33 RID: 15923 RVA: 0x0014F174 File Offset: 0x0014D374
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 150975, XrefRangeEnd = 151098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<float> Method_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_PDM_0(Il2CppStructArray<float> param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}
	}

	// Token: 0x06003E34 RID: 15924 RVA: 0x0014F1D4 File Offset: 0x0014D3D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151098, XrefRangeEnd = 151103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector4 Method_Private_Static_Vector4_Vector4_PDM_0(Vector4 param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Vector4_Vector4_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003E35 RID: 15925 RVA: 0x0014F228 File Offset: 0x0014D428
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151112, RefRangeEnd = 151113, XrefRangeStart = 151103, XrefRangeEnd = 151112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 Method_Private_Static_Vector3_Vector3_PDM_0(Vector3 param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Vector3_Vector3_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003E36 RID: 15926 RVA: 0x0014F27C File Offset: 0x0014D47C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151123, RefRangeEnd = 151124, XrefRangeStart = 151113, XrefRangeEnd = 151123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 Method_Private_Static_Vector3_Vector3_PDM_1(Vector3 param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Vector3_Vector3_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003E37 RID: 15927 RVA: 0x0014F2D0 File Offset: 0x0014D4D0
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DDKKHPLJKDB");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "GCCNOOGMHMJ");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "NGBFDHICCPC");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "DCKFBFIIJIL");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "CBFKEFGGEGA");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "LCLNBNFJOOL");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "POEMMKHIDPL");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, "KOMPJKBGLAC");
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Void_Vector3_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, 100673354);
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, 100673355);
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Vector4_Vector4_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, 100673356);
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Vector3_Vector3_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, 100673357);
		ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeMethodInfoPtr_Method_Private_Static_Vector3_Vector3_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique>.NativeClassPtr, 100673358);
	}

	// Token: 0x06003E38 RID: 15928 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000BF0 RID: 3056
	// (get) Token: 0x06003E39 RID: 15929 RVA: 0x0014F3F0 File Offset: 0x0014D5F0
	// (set) Token: 0x06003E3A RID: 15930 RVA: 0x0014F40E File Offset: 0x0014D60E
	public unsafe static Vector4 field_Private_Static_Vector4_0
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_0, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_0, (void*)(&value));
		}
	}

	// Token: 0x17000BF1 RID: 3057
	// (get) Token: 0x06003E3B RID: 15931 RVA: 0x0014F420 File Offset: 0x0014D620
	// (set) Token: 0x06003E3C RID: 15932 RVA: 0x0014F43E File Offset: 0x0014D63E
	public unsafe static Vector4 field_Private_Static_Vector4_1
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_1, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_1, (void*)(&value));
		}
	}

	// Token: 0x17000BF2 RID: 3058
	// (get) Token: 0x06003E3D RID: 15933 RVA: 0x0014F450 File Offset: 0x0014D650
	// (set) Token: 0x06003E3E RID: 15934 RVA: 0x0014F46E File Offset: 0x0014D66E
	public unsafe static Vector4 field_Private_Static_Vector4_2
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_2, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_2, (void*)(&value));
		}
	}

	// Token: 0x17000BF3 RID: 3059
	// (get) Token: 0x06003E3F RID: 15935 RVA: 0x0014F480 File Offset: 0x0014D680
	// (set) Token: 0x06003E40 RID: 15936 RVA: 0x0014F49E File Offset: 0x0014D69E
	public unsafe static Vector4 field_Private_Static_Vector4_3
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_3, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_3, (void*)(&value));
		}
	}

	// Token: 0x17000BF4 RID: 3060
	// (get) Token: 0x06003E41 RID: 15937 RVA: 0x0014F4B0 File Offset: 0x0014D6B0
	// (set) Token: 0x06003E42 RID: 15938 RVA: 0x0014F4CE File Offset: 0x0014D6CE
	public unsafe static Vector4 field_Private_Static_Vector4_4
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_4, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_4, (void*)(&value));
		}
	}

	// Token: 0x17000BF5 RID: 3061
	// (get) Token: 0x06003E43 RID: 15939 RVA: 0x0014F4E0 File Offset: 0x0014D6E0
	// (set) Token: 0x06003E44 RID: 15940 RVA: 0x0014F4FE File Offset: 0x0014D6FE
	public unsafe static Vector4 field_Private_Static_Vector4_5
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_5, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_5, (void*)(&value));
		}
	}

	// Token: 0x17000BF6 RID: 3062
	// (get) Token: 0x06003E45 RID: 15941 RVA: 0x0014F510 File Offset: 0x0014D710
	// (set) Token: 0x06003E46 RID: 15942 RVA: 0x0014F52E File Offset: 0x0014D72E
	public unsafe static Vector4 field_Private_Static_Vector4_6
	{
		get
		{
			Vector4 vector;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_6, (void*)(&vector));
			return vector;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedVeGCNGVeDCCBLCVePOKOUnique.NativeFieldInfoPtr_field_Private_Static_Vector4_6, (void*)(&value));
		}
	}

	// Token: 0x040032F3 RID: 13043
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_0;

	// Token: 0x040032F4 RID: 13044
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_1;

	// Token: 0x040032F5 RID: 13045
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_2;

	// Token: 0x040032F6 RID: 13046
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_3;

	// Token: 0x040032F7 RID: 13047
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_4;

	// Token: 0x040032F8 RID: 13048
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_5;

	// Token: 0x040032F9 RID: 13049
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Vector4_6;

	// Token: 0x040032FA RID: 13050
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Vector3_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_PDM_0;

	// Token: 0x040032FB RID: 13051
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_PDM_0;

	// Token: 0x040032FC RID: 13052
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Vector4_Vector4_PDM_0;

	// Token: 0x040032FD RID: 13053
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Vector3_Vector3_PDM_0;

	// Token: 0x040032FE RID: 13054
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Vector3_Vector3_PDM_1;
}
