using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000043 RID: 67
	public class MediaTypeHeaderValue : Object
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0001271C File Offset: 0x0001091C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1130569, RefRangeEnd = 1130571, XrefRangeStart = 1130554, XrefRangeEnd = 1130569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaTypeHeaderValue(string mediaType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(mediaType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00012780 File Offset: 0x00010980
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130604, RefRangeEnd = 1130605, XrefRangeStart = 1130571, XrefRangeEnd = 1130604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaTypeHeaderValue(MediaTypeHeaderValue source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr__ctor_Protected_Void_MediaTypeHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000127E4 File Offset: 0x000109E4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaTypeHeaderValue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00012830 File Offset: 0x00010A30
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0001287C File Offset: 0x00010A7C
		public unsafe string CharSet
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1130623, RefRangeEnd = 1130625, XrefRangeStart = 1130605, XrefRangeEnd = 1130623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_get_CharSet_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1130646, RefRangeEnd = 1130647, XrefRangeStart = 1130625, XrefRangeEnd = 1130646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_set_CharSet_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (set) Token: 0x0600035A RID: 858 RVA: 0x000128D8 File Offset: 0x00010AD8
		public unsafe string MediaType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130647, XrefRangeEnd = 1130661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_set_MediaType_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00012934 File Offset: 0x00010B34
		public unsafe ICollection<NameValueHeaderValue> Parameters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130661, XrefRangeEnd = 1130668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_get_Parameters_Public_get_ICollection_1_NameValueHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<NameValueHeaderValue>>(intPtr3) : null;
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0001298C File Offset: 0x00010B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130668, XrefRangeEnd = 1130672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000129E4 File Offset: 0x00010BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130672, XrefRangeEnd = 1130678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaTypeHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00012A58 File Offset: 0x00010C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130678, XrefRangeEnd = 1130682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaTypeHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00012AB4 File Offset: 0x00010CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130682, XrefRangeEnd = 1130686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaTypeHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00012B0C File Offset: 0x00010D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130686, XrefRangeEnd = 1130710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, out MediaTypeHeaderValue parsedValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_MediaTypeHeaderValue_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsedValue = ((intPtr4 == 0) ? null : new MediaTypeHeaderValue(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00012B94 File Offset: 0x00010D94
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1130737, RefRangeEnd = 1130742, XrefRangeStart = 1130710, XrefRangeEnd = 1130737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<Token> TryParseMediaType(Lexer lexer, out string media)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lexer);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.NativeMethodInfoPtr_TryParseMediaType_Internal_Static_Nullable_1_Token_Lexer_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			media = IL2CPP.Il2CppStringToManaged(intPtr);
			return new Nullable<Token>(intPtr2);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00012C10 File Offset: 0x00010E10
		// Note: this type is marked as 'beforefieldinit'.
		static MediaTypeHeaderValue()
		{
			Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "MediaTypeHeaderValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr);
			MediaTypeHeaderValue.NativeFieldInfoPtr_parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, "parameters");
			MediaTypeHeaderValue.NativeFieldInfoPtr_media_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, "media_type");
			MediaTypeHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663667);
			MediaTypeHeaderValue.NativeMethodInfoPtr__ctor_Protected_Void_MediaTypeHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663668);
			MediaTypeHeaderValue.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663669);
			MediaTypeHeaderValue.NativeMethodInfoPtr_get_CharSet_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663670);
			MediaTypeHeaderValue.NativeMethodInfoPtr_set_CharSet_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663671);
			MediaTypeHeaderValue.NativeMethodInfoPtr_set_MediaType_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663672);
			MediaTypeHeaderValue.NativeMethodInfoPtr_get_Parameters_Public_get_ICollection_1_NameValueHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663673);
			MediaTypeHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663674);
			MediaTypeHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663675);
			MediaTypeHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663676);
			MediaTypeHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663677);
			MediaTypeHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_MediaTypeHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663678);
			MediaTypeHeaderValue.NativeMethodInfoPtr_TryParseMediaType_Internal_Static_Nullable_1_Token_Lexer_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, 100663679);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00002823 File Offset: 0x00000A23
		public MediaTypeHeaderValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00012D6C File Offset: 0x00010F6C
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00012DA0 File Offset: 0x00010FA0
		public unsafe List<NameValueHeaderValue> parameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaTypeHeaderValue.NativeFieldInfoPtr_parameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<NameValueHeaderValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaTypeHeaderValue.NativeFieldInfoPtr_parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00012DC8 File Offset: 0x00010FC8
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00012DF1 File Offset: 0x00010FF1
		public unsafe string media_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaTypeHeaderValue.NativeFieldInfoPtr_media_type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaTypeHeaderValue.NativeFieldInfoPtr_media_type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_parameters;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_media_type;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_MediaTypeHeaderValue_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeMethodInfoPtr_get_CharSet_Public_get_String_0;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_set_CharSet_Public_set_Void_String_0;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeMethodInfoPtr_set_MediaType_Public_set_Void_String_0;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr_get_Parameters_Public_get_ICollection_1_NameValueHeaderValue_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_MediaTypeHeaderValue_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_TryParseMediaType_Internal_Static_Nullable_1_Token_Lexer_byref_String_0;

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("System.Net.Http.Headers.MediaTypeHeaderValue/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique : Object
		{
			// Token: 0x06000368 RID: 872 RVA: 0x00012E18 File Offset: 0x00011018
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000369 RID: 873 RVA: 0x00012E64 File Offset: 0x00011064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130550, XrefRangeEnd = 1130554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_CharSet_b__6_0(NameValueHeaderValue l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeMethodInfoPtr__get_CharSet_b__6_0_Internal_Boolean_NameValueHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600036A RID: 874 RVA: 0x00012ECC File Offset: 0x000110CC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique()
			{
				Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaTypeHeaderValue>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr);
				MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr, "<>9");
				MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr, "<>9__6_0");
				MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr, 100663681);
				MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeMethodInfoPtr__get_CharSet_b__6_0_Internal_Boolean_NameValueHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>.NativeClassPtr, 100663682);
			}

			// Token: 0x0600036B RID: 875 RVA: 0x00002823 File Offset: 0x00000A23
			public ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x0600036C RID: 876 RVA: 0x00012F48 File Offset: 0x00011148
			// (set) Token: 0x0600036D RID: 877 RVA: 0x00012F73 File Offset: 0x00011173
			public unsafe static MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x0600036E RID: 878 RVA: 0x00012F88 File Offset: 0x00011188
			// (set) Token: 0x0600036F RID: 879 RVA: 0x00012FB3 File Offset: 0x000111B3
			public unsafe static Predicate<NameValueHeaderValue> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<NameValueHeaderValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MediaTypeHeaderValue.ObjectCompilerGeneratedNPrivateSealedObPr1NaUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400025C RID: 604
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400025D RID: 605
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400025E RID: 606
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400025F RID: 607
			private static readonly IntPtr NativeMethodInfoPtr__get_CharSet_b__6_0_Internal_Boolean_NameValueHeaderValue_0;
		}
	}
}
