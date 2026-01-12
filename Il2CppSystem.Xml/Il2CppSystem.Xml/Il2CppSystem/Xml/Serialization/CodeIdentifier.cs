using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F0 RID: 240
	public class CodeIdentifier : Object
	{
		// Token: 0x060014AC RID: 5292 RVA: 0x00075774 File Offset: 0x00073974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514062, XrefRangeEnd = 514096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MakePascal(string identifier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeIdentifier.NativeMethodInfoPtr_MakePascal_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x000757C8 File Offset: 0x000739C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514096, XrefRangeEnd = 514120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MakeValid(string identifier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeIdentifier.NativeMethodInfoPtr_MakeValid_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x0007581C File Offset: 0x00073A1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 514124, RefRangeEnd = 514126, XrefRangeStart = 514120, XrefRangeEnd = 514124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidStart(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeIdentifier.NativeMethodInfoPtr_IsValidStart_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x00075870 File Offset: 0x00073A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514126, XrefRangeEnd = 514130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeIdentifier.NativeMethodInfoPtr_IsValid_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x000758C4 File Offset: 0x00073AC4
		// Note: this type is marked as 'beforefieldinit'.
		static CodeIdentifier()
		{
			Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "CodeIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr);
			CodeIdentifier.NativeFieldInfoPtr_csharp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr, "csharp");
			CodeIdentifier.NativeMethodInfoPtr_MakePascal_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr, 100666331);
			CodeIdentifier.NativeMethodInfoPtr_MakeValid_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr, 100666332);
			CodeIdentifier.NativeMethodInfoPtr_IsValidStart_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr, 100666333);
			CodeIdentifier.NativeMethodInfoPtr_IsValid_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeIdentifier>.NativeClassPtr, 100666334);
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x000021EC File Offset: 0x000003EC
		public CodeIdentifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x00075958 File Offset: 0x00073B58
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x00075983 File Offset: 0x00073B83
		public unsafe static CodeDomProvider csharp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CodeIdentifier.NativeFieldInfoPtr_csharp, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodeDomProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodeIdentifier.NativeFieldInfoPtr_csharp, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011A6 RID: 4518
		private static readonly IntPtr NativeFieldInfoPtr_csharp;

		// Token: 0x040011A7 RID: 4519
		private static readonly IntPtr NativeMethodInfoPtr_MakePascal_Public_Static_String_String_0;

		// Token: 0x040011A8 RID: 4520
		private static readonly IntPtr NativeMethodInfoPtr_MakeValid_Public_Static_String_String_0;

		// Token: 0x040011A9 RID: 4521
		private static readonly IntPtr NativeMethodInfoPtr_IsValidStart_Private_Static_Boolean_Char_0;

		// Token: 0x040011AA RID: 4522
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Private_Static_Boolean_Char_0;
	}
}
