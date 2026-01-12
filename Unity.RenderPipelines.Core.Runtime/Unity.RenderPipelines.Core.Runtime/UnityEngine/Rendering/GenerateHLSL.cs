using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200010F RID: 271
	public class GenerateHLSL : Attribute
	{
		// Token: 0x06000CCF RID: 3279 RVA: 0x0003CD2C File Offset: 0x0003AF2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932151, XrefRangeEnd = 932153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenerateHLSL(PackingRules rules = PackingRules.Exact, bool needAccessors = true, bool needSetters = false, bool needParamDebug = false, int paramDefinesStart = 1, bool omitStructDeclaration = false, bool containsPackedFields = false, bool generateCBuffer = false, int constantRegister = -1, string sourcePath = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rules;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needAccessors;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needSetters;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needParamDebug;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paramDefinesStart;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref omitStructDeclaration;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref containsPackedFields;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref generateCBuffer;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref constantRegister;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sourcePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenerateHLSL.NativeMethodInfoPtr__ctor_Public_Void_PackingRules_Boolean_Boolean_Boolean_Int32_Boolean_Boolean_Boolean_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003CE3C File Offset: 0x0003B03C
		// Note: this type is marked as 'beforefieldinit'.
		static GenerateHLSL()
		{
			Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "GenerateHLSL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr);
			GenerateHLSL.NativeFieldInfoPtr_packingRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "packingRules");
			GenerateHLSL.NativeFieldInfoPtr_containsPackedFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "containsPackedFields");
			GenerateHLSL.NativeFieldInfoPtr_needAccessors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "needAccessors");
			GenerateHLSL.NativeFieldInfoPtr_needSetters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "needSetters");
			GenerateHLSL.NativeFieldInfoPtr_needParamDebug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "needParamDebug");
			GenerateHLSL.NativeFieldInfoPtr_paramDefinesStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "paramDefinesStart");
			GenerateHLSL.NativeFieldInfoPtr_omitStructDeclaration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "omitStructDeclaration");
			GenerateHLSL.NativeFieldInfoPtr_generateCBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "generateCBuffer");
			GenerateHLSL.NativeFieldInfoPtr_constantRegister = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "constantRegister");
			GenerateHLSL.NativeFieldInfoPtr_sourcePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, "sourcePath");
			GenerateHLSL.NativeMethodInfoPtr__ctor_Public_Void_PackingRules_Boolean_Boolean_Boolean_Int32_Boolean_Boolean_Boolean_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenerateHLSL>.NativeClassPtr, 100664596);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000020D4 File Offset: 0x000002D4
		public GenerateHLSL(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0003CF48 File Offset: 0x0003B148
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x0003CF70 File Offset: 0x0003B170
		public unsafe PackingRules packingRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_packingRules);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_packingRules)) = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0003CF94 File Offset: 0x0003B194
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x0003CFBC File Offset: 0x0003B1BC
		public unsafe bool containsPackedFields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_containsPackedFields);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_containsPackedFields)) = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0003CFE0 File Offset: 0x0003B1E0
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x0003D008 File Offset: 0x0003B208
		public unsafe bool needAccessors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_needAccessors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_needAccessors)) = value;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0003D02C File Offset: 0x0003B22C
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x0003D054 File Offset: 0x0003B254
		public unsafe bool needSetters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_needSetters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_needSetters)) = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0003D078 File Offset: 0x0003B278
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x0003D0A0 File Offset: 0x0003B2A0
		public unsafe bool needParamDebug
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_needParamDebug);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_needParamDebug)) = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0003D0C4 File Offset: 0x0003B2C4
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x0003D0EC File Offset: 0x0003B2EC
		public unsafe int paramDefinesStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_paramDefinesStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_paramDefinesStart)) = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0003D110 File Offset: 0x0003B310
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x0003D138 File Offset: 0x0003B338
		public unsafe bool omitStructDeclaration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_omitStructDeclaration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_omitStructDeclaration)) = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0003D15C File Offset: 0x0003B35C
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x0003D184 File Offset: 0x0003B384
		public unsafe bool generateCBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_generateCBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_generateCBuffer)) = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0003D1A8 File Offset: 0x0003B3A8
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x0003D1D0 File Offset: 0x0003B3D0
		public unsafe int constantRegister
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_constantRegister);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_constantRegister)) = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0003D1F4 File Offset: 0x0003B3F4
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x0003D21D File Offset: 0x0003B41D
		public unsafe string sourcePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_sourcePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenerateHLSL.NativeFieldInfoPtr_sourcePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeFieldInfoPtr_packingRules;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeFieldInfoPtr_containsPackedFields;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeFieldInfoPtr_needAccessors;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeFieldInfoPtr_needSetters;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeFieldInfoPtr_needParamDebug;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeFieldInfoPtr_paramDefinesStart;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeFieldInfoPtr_omitStructDeclaration;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeFieldInfoPtr_generateCBuffer;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeFieldInfoPtr_constantRegister;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeFieldInfoPtr_sourcePath;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PackingRules_Boolean_Boolean_Boolean_Int32_Boolean_Boolean_Boolean_Int32_String_0;
	}
}
