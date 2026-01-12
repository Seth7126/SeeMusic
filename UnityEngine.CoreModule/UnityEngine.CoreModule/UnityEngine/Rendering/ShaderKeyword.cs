using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000908 RID: 2312
	public sealed class ShaderKeyword : ValueType
	{
		// Token: 0x0600314F RID: 12623 RVA: 0x0009FCDC File Offset: 0x0009DEDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845168, XrefRangeEnd = 845170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetGlobalKeywordCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderKeyword.NativeMethodInfoPtr_GetGlobalKeywordCount_Internal_Static_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x0009FD20 File Offset: 0x0009DF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845170, XrefRangeEnd = 845172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetGlobalKeywordIndex(string keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderKeyword.NativeMethodInfoPtr_GetGlobalKeywordIndex_Internal_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x0009FD78 File Offset: 0x0009DF78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845172, XrefRangeEnd = 845174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateGlobalKeyword(string keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderKeyword.NativeMethodInfoPtr_CreateGlobalKeyword_Internal_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x0009FDC4 File Offset: 0x0009DFC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845174, XrefRangeEnd = 845183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShaderKeyword(string keywordName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keywordName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderKeyword.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x0009FE2C File Offset: 0x0009E02C
		[CallerCount(73)]
		[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderKeyword.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x0009FE7C File Offset: 0x0009E07C
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderKeyword()
		{
			Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "ShaderKeyword");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr);
			ShaderKeyword.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, "m_Name");
			ShaderKeyword.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, "m_Index");
			ShaderKeyword.NativeFieldInfoPtr_m_IsLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, "m_IsLocal");
			ShaderKeyword.NativeFieldInfoPtr_m_IsCompute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, "m_IsCompute");
			ShaderKeyword.NativeFieldInfoPtr_m_IsValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, "m_IsValid");
			ShaderKeyword.NativeMethodInfoPtr_GetGlobalKeywordCount_Internal_Static_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, 100666957);
			ShaderKeyword.NativeMethodInfoPtr_GetGlobalKeywordIndex_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, 100666958);
			ShaderKeyword.NativeMethodInfoPtr_CreateGlobalKeyword_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, 100666959);
			ShaderKeyword.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, 100666960);
			ShaderKeyword.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr, 100666961);
			ShaderKeyword.GetKeywordCountDelegateField = IL2CPP.ResolveICall<ShaderKeyword.GetKeywordCountDelegate>("UnityEngine.Rendering.ShaderKeyword::GetKeywordCount");
			ShaderKeyword.GetKeywordIndexDelegateField = IL2CPP.ResolveICall<ShaderKeyword.GetKeywordIndexDelegate>("UnityEngine.Rendering.ShaderKeyword::GetKeywordIndex");
			ShaderKeyword.GetComputeShaderKeywordCountDelegateField = IL2CPP.ResolveICall<ShaderKeyword.GetComputeShaderKeywordCountDelegate>("UnityEngine.Rendering.ShaderKeyword::GetComputeShaderKeywordCount");
			ShaderKeyword.GetComputeShaderKeywordIndexDelegateField = IL2CPP.ResolveICall<ShaderKeyword.GetComputeShaderKeywordIndexDelegate>("UnityEngine.Rendering.ShaderKeyword::GetComputeShaderKeywordIndex");
			ShaderKeyword.GetGlobalShaderKeywordTypeDelegateField = IL2CPP.ResolveICall<ShaderKeyword.GetGlobalShaderKeywordTypeDelegate>("UnityEngine.Rendering.ShaderKeyword::GetGlobalShaderKeywordType");
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x00004B12 File Offset: 0x00002D12
		public ShaderKeyword(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x0009FFBF File Offset: 0x0009E1BF
		public ShaderKeyword()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderKeyword>.NativeClassPtr))
		{
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06003157 RID: 12631 RVA: 0x0009FFD4 File Offset: 0x0009E1D4
		// (set) Token: 0x06003158 RID: 12632 RVA: 0x0009FFFD File Offset: 0x0009E1FD
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06003159 RID: 12633 RVA: 0x000A0024 File Offset: 0x0009E224
		// (set) Token: 0x0600315A RID: 12634 RVA: 0x000A004C File Offset: 0x0009E24C
		public unsafe uint m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_Index)) = value;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x0600315B RID: 12635 RVA: 0x000A0070 File Offset: 0x0009E270
		// (set) Token: 0x0600315C RID: 12636 RVA: 0x000A0098 File Offset: 0x0009E298
		public unsafe bool m_IsLocal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_IsLocal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_IsLocal)) = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x000A00BC File Offset: 0x0009E2BC
		// (set) Token: 0x0600315E RID: 12638 RVA: 0x000A00E4 File Offset: 0x0009E2E4
		public unsafe bool m_IsCompute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_IsCompute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_IsCompute)) = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x000A0108 File Offset: 0x0009E308
		// (set) Token: 0x06003160 RID: 12640 RVA: 0x000A0130 File Offset: 0x0009E330
		public unsafe bool m_IsValid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_IsValid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderKeyword.NativeFieldInfoPtr_m_IsValid)) = value;
			}
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x000A0151 File Offset: 0x0009E351
		public static uint GetKeywordCount(Shader shader)
		{
			return ShaderKeyword.GetKeywordCountDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader));
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x000A0166 File Offset: 0x0009E366
		public static uint GetKeywordIndex(Shader shader, string keyword)
		{
			return ShaderKeyword.GetKeywordIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), IL2CPP.ManagedStringToIl2Cpp(keyword));
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x000A0184 File Offset: 0x0009E384
		public static uint GetComputeShaderKeywordCount(ComputeShader shader)
		{
			return ShaderKeyword.GetComputeShaderKeywordCountDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader));
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x000A0199 File Offset: 0x0009E399
		public static uint GetComputeShaderKeywordIndex(ComputeShader shader, string keyword)
		{
			return ShaderKeyword.GetComputeShaderKeywordIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), IL2CPP.ManagedStringToIl2Cpp(keyword));
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x000A01B7 File Offset: 0x0009E3B7
		public static ShaderKeywordType GetGlobalShaderKeywordType(uint keyword)
		{
			return ShaderKeyword.GetGlobalShaderKeywordTypeDelegateField(keyword);
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x000A01C8 File Offset: 0x0009E3C8
		public string name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x000A01E0 File Offset: 0x0009E3E0
		public static ShaderKeywordType GetGlobalKeywordType(ShaderKeyword index)
		{
			bool flag = index.IsValid();
			ShaderKeywordType shaderKeywordType;
			if (flag)
			{
				shaderKeywordType = ShaderKeyword.GetGlobalShaderKeywordType(index.m_Index);
			}
			else
			{
				shaderKeywordType = ShaderKeywordType.UserDefined;
			}
			return shaderKeywordType;
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x000A0210 File Offset: 0x0009E410
		public static bool IsKeywordLocal(ShaderKeyword keyword)
		{
			return keyword.m_IsLocal;
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x000A0228 File Offset: 0x0009E428
		public bool IsValid()
		{
			return this.m_IsValid;
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000A0240 File Offset: 0x0009E440
		public bool IsValid(ComputeShader shader)
		{
			return this.m_IsValid;
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x000A0258 File Offset: 0x0009E458
		public bool IsValid(Shader shader)
		{
			return this.m_IsValid;
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x0600316C RID: 12652 RVA: 0x000A0270 File Offset: 0x0009E470
		public int index
		{
			get
			{
				return (int)this.m_Index;
			}
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000A0288 File Offset: 0x0009E488
		public static ShaderKeywordType GetKeywordType(Shader shader, ShaderKeyword index)
		{
			return ShaderKeywordType.UserDefined;
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000A029C File Offset: 0x0009E49C
		public static ShaderKeywordType GetKeywordType(ComputeShader shader, ShaderKeyword index)
		{
			return ShaderKeywordType.UserDefined;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000A02B0 File Offset: 0x0009E4B0
		public static string GetGlobalKeywordName(ShaderKeyword index)
		{
			return index.m_Name;
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000A02C8 File Offset: 0x0009E4C8
		public static string GetKeywordName(Shader shader, ShaderKeyword index)
		{
			return index.m_Name;
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x000A02E0 File Offset: 0x0009E4E0
		public static string GetKeywordName(ComputeShader shader, ShaderKeyword index)
		{
			return index.m_Name;
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x000A02F8 File Offset: 0x0009E4F8
		public unsafe ShaderKeywordType GetKeywordType()
		{
			return ShaderKeyword.GetGlobalKeywordType(*this);
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000A0318 File Offset: 0x0009E518
		public unsafe string GetKeywordName()
		{
			return ShaderKeyword.GetGlobalKeywordName(*this);
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000A0338 File Offset: 0x0009E538
		public string GetName()
		{
			return this.GetKeywordName();
		}

		// Token: 0x04001F4F RID: 8015
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001F50 RID: 8016
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04001F51 RID: 8017
		private static readonly IntPtr NativeFieldInfoPtr_m_IsLocal;

		// Token: 0x04001F52 RID: 8018
		private static readonly IntPtr NativeFieldInfoPtr_m_IsCompute;

		// Token: 0x04001F53 RID: 8019
		private static readonly IntPtr NativeFieldInfoPtr_m_IsValid;

		// Token: 0x04001F54 RID: 8020
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalKeywordCount_Internal_Static_UInt32_0;

		// Token: 0x04001F55 RID: 8021
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalKeywordIndex_Internal_Static_UInt32_String_0;

		// Token: 0x04001F56 RID: 8022
		private static readonly IntPtr NativeMethodInfoPtr_CreateGlobalKeyword_Internal_Static_Void_String_0;

		// Token: 0x04001F57 RID: 8023
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001F58 RID: 8024
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001F59 RID: 8025
		private static readonly ShaderKeyword.GetKeywordCountDelegate GetKeywordCountDelegateField;

		// Token: 0x04001F5A RID: 8026
		private static readonly ShaderKeyword.GetKeywordIndexDelegate GetKeywordIndexDelegateField;

		// Token: 0x04001F5B RID: 8027
		private static readonly ShaderKeyword.GetComputeShaderKeywordCountDelegate GetComputeShaderKeywordCountDelegateField;

		// Token: 0x04001F5C RID: 8028
		private static readonly ShaderKeyword.GetComputeShaderKeywordIndexDelegate GetComputeShaderKeywordIndexDelegateField;

		// Token: 0x04001F5D RID: 8029
		private static readonly ShaderKeyword.GetGlobalShaderKeywordTypeDelegate GetGlobalShaderKeywordTypeDelegateField;

		// Token: 0x02000909 RID: 2313
		// (Invoke) Token: 0x06003176 RID: 12662
		private delegate uint GetKeywordCountDelegate(IntPtr shader);

		// Token: 0x0200090A RID: 2314
		// (Invoke) Token: 0x06003178 RID: 12664
		private delegate uint GetKeywordIndexDelegate(IntPtr shader, IntPtr keyword);

		// Token: 0x0200090B RID: 2315
		// (Invoke) Token: 0x0600317A RID: 12666
		private delegate uint GetComputeShaderKeywordCountDelegate(IntPtr shader);

		// Token: 0x0200090C RID: 2316
		// (Invoke) Token: 0x0600317C RID: 12668
		private delegate uint GetComputeShaderKeywordIndexDelegate(IntPtr shader, IntPtr keyword);

		// Token: 0x0200090D RID: 2317
		// (Invoke) Token: 0x0600317E RID: 12670
		private delegate ShaderKeywordType GetGlobalShaderKeywordTypeDelegate(uint keyword);
	}
}
