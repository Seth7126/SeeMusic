using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Xsl.Runtime
{
	// Token: 0x0200014B RID: 331
	public sealed class StringConcat : ValueType
	{
		// Token: 0x06001A4C RID: 6732 RVA: 0x0009235C File Offset: 0x0009055C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521741, RefRangeEnd = 521742, XrefRangeStart = 521740, XrefRangeEnd = 521741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringConcat.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x000923A4 File Offset: 0x000905A4
		public unsafe int Count
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringConcat.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x000923FC File Offset: 0x000905FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 521748, RefRangeEnd = 521750, XrefRangeStart = 521742, XrefRangeEnd = 521748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringConcat.NativeMethodInfoPtr_GetResult_Public_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0009244C File Offset: 0x0009064C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521774, RefRangeEnd = 521775, XrefRangeStart = 521750, XrefRangeEnd = 521774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConcatNoDelimiter(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringConcat.NativeMethodInfoPtr_ConcatNoDelimiter_Internal_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x000924AC File Offset: 0x000906AC
		// Note: this type is marked as 'beforefieldinit'.
		static StringConcat()
		{
			Il2CppClassPointerStore<StringConcat>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Xsl.Runtime", "StringConcat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringConcat>.NativeClassPtr);
			StringConcat.NativeFieldInfoPtr_s1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "s1");
			StringConcat.NativeFieldInfoPtr_s2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "s2");
			StringConcat.NativeFieldInfoPtr_s3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "s3");
			StringConcat.NativeFieldInfoPtr_s4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "s4");
			StringConcat.NativeFieldInfoPtr_delimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "delimiter");
			StringConcat.NativeFieldInfoPtr_strList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "strList");
			StringConcat.NativeFieldInfoPtr_idxStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, "idxStr");
			StringConcat.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, 100666998);
			StringConcat.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, 100666999);
			StringConcat.NativeMethodInfoPtr_GetResult_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, 100667000);
			StringConcat.NativeMethodInfoPtr_ConcatNoDelimiter_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringConcat>.NativeClassPtr, 100667001);
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x0000A113 File Offset: 0x00008313
		public StringConcat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x000925B8 File Offset: 0x000907B8
		public StringConcat()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringConcat>.NativeClassPtr))
		{
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x000925CC File Offset: 0x000907CC
		// (set) Token: 0x06001A54 RID: 6740 RVA: 0x000925F5 File Offset: 0x000907F5
		public unsafe string s1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x0009261C File Offset: 0x0009081C
		// (set) Token: 0x06001A56 RID: 6742 RVA: 0x00092645 File Offset: 0x00090845
		public unsafe string s2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x0009266C File Offset: 0x0009086C
		// (set) Token: 0x06001A58 RID: 6744 RVA: 0x00092695 File Offset: 0x00090895
		public unsafe string s3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x000926BC File Offset: 0x000908BC
		// (set) Token: 0x06001A5A RID: 6746 RVA: 0x000926E5 File Offset: 0x000908E5
		public unsafe string s4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s4);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_s4), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x0009270C File Offset: 0x0009090C
		// (set) Token: 0x06001A5C RID: 6748 RVA: 0x00092735 File Offset: 0x00090935
		public unsafe string delimiter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_delimiter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_delimiter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x0009275C File Offset: 0x0009095C
		// (set) Token: 0x06001A5E RID: 6750 RVA: 0x00092790 File Offset: 0x00090990
		public unsafe List<string> strList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_strList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_strList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x000927B8 File Offset: 0x000909B8
		// (set) Token: 0x06001A60 RID: 6752 RVA: 0x000927E0 File Offset: 0x000909E0
		public unsafe int idxStr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_idxStr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringConcat.NativeFieldInfoPtr_idxStr)) = value;
			}
		}

		// Token: 0x04001565 RID: 5477
		private static readonly IntPtr NativeFieldInfoPtr_s1;

		// Token: 0x04001566 RID: 5478
		private static readonly IntPtr NativeFieldInfoPtr_s2;

		// Token: 0x04001567 RID: 5479
		private static readonly IntPtr NativeFieldInfoPtr_s3;

		// Token: 0x04001568 RID: 5480
		private static readonly IntPtr NativeFieldInfoPtr_s4;

		// Token: 0x04001569 RID: 5481
		private static readonly IntPtr NativeFieldInfoPtr_delimiter;

		// Token: 0x0400156A RID: 5482
		private static readonly IntPtr NativeFieldInfoPtr_strList;

		// Token: 0x0400156B RID: 5483
		private static readonly IntPtr NativeFieldInfoPtr_idxStr;

		// Token: 0x0400156C RID: 5484
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400156D RID: 5485
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Internal_get_Int32_0;

		// Token: 0x0400156E RID: 5486
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_String_0;

		// Token: 0x0400156F RID: 5487
		private static readonly IntPtr NativeMethodInfoPtr_ConcatNoDelimiter_Internal_Void_String_0;
	}
}
