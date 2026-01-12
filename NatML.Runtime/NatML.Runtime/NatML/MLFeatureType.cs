using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NatML
{
	// Token: 0x02000015 RID: 21
	public class MLFeatureType : Object
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00005EE4 File Offset: 0x000040E4
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLFeatureType(string name, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureType.NativeMethodInfoPtr__ctor_Protected_Void_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005F60 File Offset: 0x00004160
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120448, RefRangeEnd = 1120450, XrefRangeStart = 1120448, XrefRangeEnd = 1120448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator bool(MLFeatureType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeatureType.NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_MLFeatureType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005FB8 File Offset: 0x000041B8
		// Note: this type is marked as 'beforefieldinit'.
		static MLFeatureType()
		{
			Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLFeatureType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr);
			MLFeatureType.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr, "name");
			MLFeatureType.NativeFieldInfoPtr_dataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr, "dataType");
			MLFeatureType.NativeMethodInfoPtr__ctor_Protected_Void_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr, 100663368);
			MLFeatureType.NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeatureType>.NativeClassPtr, 100663369);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002833 File Offset: 0x00000A33
		public MLFeatureType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006038 File Offset: 0x00004238
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00006061 File Offset: 0x00004261
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeatureType.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeatureType.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006088 File Offset: 0x00004288
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000060BC File Offset: 0x000042BC
		public unsafe Type dataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeatureType.NativeFieldInfoPtr_dataType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeatureType.NativeFieldInfoPtr_dataType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_dataType;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_Type_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_MLFeatureType_0;
	}
}
