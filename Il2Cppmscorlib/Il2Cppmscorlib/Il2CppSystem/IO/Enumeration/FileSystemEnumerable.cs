using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.IO.Enumeration
{
	// Token: 0x020007B1 RID: 1969
	public class FileSystemEnumerable<TResult> : Object
	{
		// Token: 0x060062EC RID: 25324 RVA: 0x0021AE44 File Offset: 0x00219044
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1376378, RefRangeEnd = 1376384, XrefRangeStart = 1376352, XrefRangeEnd = 1376378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileSystemEnumerable(string directory, FileSystemEnumerable<TResult>.FindTransform transform, EnumerationOptions options = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.NativeMethodInfoPtr__ctor_Public_Void_String_FindTransform_TResult_EnumerationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x060062ED RID: 25325 RVA: 0x0021AED8 File Offset: 0x002190D8
		// (set) Token: 0x060062EE RID: 25326 RVA: 0x0021AF30 File Offset: 0x00219130
		public unsafe FileSystemEnumerable<TResult>.FindPredicate ShouldIncludePredicate
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.NativeMethodInfoPtr_get_ShouldIncludePredicate_Public_get_FindPredicate_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>.FindPredicate>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.NativeMethodInfoPtr_set_ShouldIncludePredicate_Public_set_Void_FindPredicate_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x060062EF RID: 25327 RVA: 0x0021AF8C File Offset: 0x0021918C
		public unsafe FileSystemEnumerable<TResult>.FindPredicate ShouldRecursePredicate
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.NativeMethodInfoPtr_get_ShouldRecursePredicate_Public_get_FindPredicate_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>.FindPredicate>(intPtr3) : null;
			}
		}

		// Token: 0x060062F0 RID: 25328 RVA: 0x0021AFE4 File Offset: 0x002191E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376384, XrefRangeEnd = 1376387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<TResult> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
		}

		// Token: 0x060062F1 RID: 25329 RVA: 0x0021B03C File Offset: 0x0021923C
		[CallerCount(0)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060062F2 RID: 25330 RVA: 0x0021B094 File Offset: 0x00219294
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystemEnumerable()
		{
			Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO.Enumeration", "FileSystemEnumerable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr);
			FileSystemEnumerable<TResult>.NativeFieldInfoPtr__enumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "_enumerator");
			FileSystemEnumerable<TResult>.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "_transform");
			FileSystemEnumerable<TResult>.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "_options");
			FileSystemEnumerable<TResult>.NativeFieldInfoPtr__directory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "_directory");
			FileSystemEnumerable<TResult>.NativeFieldInfoPtr_field_Private_FindPredicate_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "<ShouldIncludePredicate>k__BackingField");
			FileSystemEnumerable<TResult>.NativeFieldInfoPtr_field_Private_FindPredicate_TResult_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "<ShouldRecursePredicate>k__BackingField");
			FileSystemEnumerable<TResult>.NativeMethodInfoPtr__ctor_Public_Void_String_FindTransform_TResult_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, 100676585);
			FileSystemEnumerable<TResult>.NativeMethodInfoPtr_get_ShouldIncludePredicate_Public_get_FindPredicate_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, 100676586);
			FileSystemEnumerable<TResult>.NativeMethodInfoPtr_set_ShouldIncludePredicate_Public_set_Void_FindPredicate_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, 100676587);
			FileSystemEnumerable<TResult>.NativeMethodInfoPtr_get_ShouldRecursePredicate_Public_get_FindPredicate_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, 100676588);
			FileSystemEnumerable<TResult>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, 100676589);
			FileSystemEnumerable<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, 100676590);
		}

		// Token: 0x060062F3 RID: 25331 RVA: 0x0000215C File Offset: 0x0000035C
		public FileSystemEnumerable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x060062F4 RID: 25332 RVA: 0x0021B1F0 File Offset: 0x002193F0
		// (set) Token: 0x060062F5 RID: 25333 RVA: 0x0021B224 File Offset: 0x00219424
		public unsafe FileSystemEnumerable<TResult>.DelegateEnumerator _enumerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__enumerator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>.DelegateEnumerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__enumerator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x060062F6 RID: 25334 RVA: 0x0021B24C File Offset: 0x0021944C
		// (set) Token: 0x060062F7 RID: 25335 RVA: 0x0021B280 File Offset: 0x00219480
		public unsafe FileSystemEnumerable<TResult>.FindTransform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>.FindTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x060062F8 RID: 25336 RVA: 0x0021B2A8 File Offset: 0x002194A8
		// (set) Token: 0x060062F9 RID: 25337 RVA: 0x0021B2DC File Offset: 0x002194DC
		public unsafe EnumerationOptions _options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__options);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__options), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x060062FA RID: 25338 RVA: 0x0021B304 File Offset: 0x00219504
		// (set) Token: 0x060062FB RID: 25339 RVA: 0x0021B32D File Offset: 0x0021952D
		public unsafe string _directory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__directory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr__directory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x060062FC RID: 25340 RVA: 0x0021B354 File Offset: 0x00219554
		// (set) Token: 0x060062FD RID: 25341 RVA: 0x0021B388 File Offset: 0x00219588
		public unsafe FileSystemEnumerable<TResult>.FindPredicate field_Private_FindPredicate_TResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr_field_Private_FindPredicate_TResult_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>.FindPredicate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr_field_Private_FindPredicate_TResult_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x060062FE RID: 25342 RVA: 0x0021B3B0 File Offset: 0x002195B0
		// (set) Token: 0x060062FF RID: 25343 RVA: 0x0021B3E4 File Offset: 0x002195E4
		public unsafe FileSystemEnumerable<TResult>.FindPredicate field_Private_FindPredicate_TResult_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr_field_Private_FindPredicate_TResult_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>.FindPredicate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.NativeFieldInfoPtr_field_Private_FindPredicate_TResult_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400522F RID: 21039
		private static readonly IntPtr NativeFieldInfoPtr__enumerator;

		// Token: 0x04005230 RID: 21040
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x04005231 RID: 21041
		private static readonly IntPtr NativeFieldInfoPtr__options;

		// Token: 0x04005232 RID: 21042
		private static readonly IntPtr NativeFieldInfoPtr__directory;

		// Token: 0x04005233 RID: 21043
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FindPredicate_TResult_0;

		// Token: 0x04005234 RID: 21044
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FindPredicate_TResult_1;

		// Token: 0x04005235 RID: 21045
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_FindTransform_TResult_EnumerationOptions_0;

		// Token: 0x04005236 RID: 21046
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldIncludePredicate_Public_get_FindPredicate_TResult_0;

		// Token: 0x04005237 RID: 21047
		private static readonly IntPtr NativeMethodInfoPtr_set_ShouldIncludePredicate_Public_set_Void_FindPredicate_TResult_0;

		// Token: 0x04005238 RID: 21048
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldRecursePredicate_Public_get_FindPredicate_TResult_0;

		// Token: 0x04005239 RID: 21049
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TResult_0;

		// Token: 0x0400523A RID: 21050
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x020007B2 RID: 1970
		public sealed class FindPredicate : MulticastDelegate
		{
			// Token: 0x06006300 RID: 25344 RVA: 0x0021B40C File Offset: 0x0021960C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1376330, RefRangeEnd = 1376336, XrefRangeStart = 1376323, XrefRangeEnd = 1376330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FindPredicate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindPredicate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.FindPredicate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006301 RID: 25345 RVA: 0x0021B484 File Offset: 0x00219684
			[CallerCount(0)]
			public unsafe bool Invoke(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.FindPredicate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06006302 RID: 25346 RVA: 0x0021B4EC File Offset: 0x002196EC
			// Note: this type is marked as 'beforefieldinit'.
			static FindPredicate()
			{
				Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindPredicate>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "FindPredicate"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				FileSystemEnumerable<TResult>.FindPredicate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindPredicate>.NativeClassPtr, 100676591);
				FileSystemEnumerable<TResult>.FindPredicate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindPredicate>.NativeClassPtr, 100676592);
			}

			// Token: 0x06006303 RID: 25347 RVA: 0x00005EF1 File Offset: 0x000040F1
			public FindPredicate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400523B RID: 21051
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400523C RID: 21052
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_byref_FileSystemEntry_0;
		}

		// Token: 0x020007B3 RID: 1971
		public sealed class FindTransform : MulticastDelegate
		{
			// Token: 0x06006304 RID: 25348 RVA: 0x0021B570 File Offset: 0x00219770
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1376343, RefRangeEnd = 1376349, XrefRangeStart = 1376336, XrefRangeEnd = 1376343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FindTransform(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindTransform>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.FindTransform.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006305 RID: 25349 RVA: 0x0021B5E8 File Offset: 0x002197E8
			[CallerCount(0)]
			public unsafe TResult Invoke(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.FindTransform.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x06006306 RID: 25350 RVA: 0x0021B650 File Offset: 0x00219850
			// Note: this type is marked as 'beforefieldinit'.
			static FindTransform()
			{
				Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindTransform>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "FindTransform"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				FileSystemEnumerable<TResult>.FindTransform.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindTransform>.NativeClassPtr, 100676593);
				FileSystemEnumerable<TResult>.FindTransform.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.FindTransform>.NativeClassPtr, 100676594);
			}

			// Token: 0x06006307 RID: 25351 RVA: 0x00005EF1 File Offset: 0x000040F1
			public FindTransform(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400523D RID: 21053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400523E RID: 21054
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_byref_FileSystemEntry_0;
		}

		// Token: 0x020007B4 RID: 1972
		public sealed class DelegateEnumerator : FileSystemEnumerator<TResult>
		{
			// Token: 0x06006308 RID: 25352 RVA: 0x0021B6D4 File Offset: 0x002198D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376349, XrefRangeEnd = 1376351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DelegateEnumerator(FileSystemEnumerable<TResult> enumerable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerable);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr__ctor_Public_Void_FileSystemEnumerable_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006309 RID: 25353 RVA: 0x0021B738 File Offset: 0x00219938
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376351, XrefRangeEnd = 1376352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override TResult TransformEntry(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr_TransformEntry_Protected_Virtual_TResult_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x0600630A RID: 25354 RVA: 0x0021B7A0 File Offset: 0x002199A0
			[CallerCount(0)]
			public unsafe override bool ShouldRecurseIntoEntry(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr_ShouldRecurseIntoEntry_Protected_Virtual_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600630B RID: 25355 RVA: 0x0021B808 File Offset: 0x00219A08
			[CallerCount(0)]
			public unsafe override bool ShouldIncludeEntry(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr_ShouldIncludeEntry_Protected_Virtual_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600630C RID: 25356 RVA: 0x0021B870 File Offset: 0x00219A70
			// Note: this type is marked as 'beforefieldinit'.
			static DelegateEnumerator()
			{
				Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerable<TResult>>.NativeClassPtr, "DelegateEnumerator"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr);
				FileSystemEnumerable<TResult>.DelegateEnumerator.NativeFieldInfoPtr__enumerable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr, "_enumerable");
				FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr__ctor_Public_Void_FileSystemEnumerable_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr, 100676595);
				FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr_TransformEntry_Protected_Virtual_TResult_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr, 100676596);
				FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr_ShouldRecurseIntoEntry_Protected_Virtual_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr, 100676597);
				FileSystemEnumerable<TResult>.DelegateEnumerator.NativeMethodInfoPtr_ShouldIncludeEntry_Protected_Virtual_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerable<TResult>.DelegateEnumerator>.NativeClassPtr, 100676598);
			}

			// Token: 0x0600630D RID: 25357 RVA: 0x0021B93A File Offset: 0x00219B3A
			public DelegateEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001922 RID: 6434
			// (get) Token: 0x0600630E RID: 25358 RVA: 0x0021B944 File Offset: 0x00219B44
			// (set) Token: 0x0600630F RID: 25359 RVA: 0x0021B978 File Offset: 0x00219B78
			public unsafe FileSystemEnumerable<TResult> _enumerable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.DelegateEnumerator.NativeFieldInfoPtr__enumerable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerable<TResult>.DelegateEnumerator.NativeFieldInfoPtr__enumerable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400523F RID: 21055
			private static readonly IntPtr NativeFieldInfoPtr__enumerable;

			// Token: 0x04005240 RID: 21056
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FileSystemEnumerable_1_TResult_0;

			// Token: 0x04005241 RID: 21057
			private static readonly IntPtr NativeMethodInfoPtr_TransformEntry_Protected_Virtual_TResult_byref_FileSystemEntry_0;

			// Token: 0x04005242 RID: 21058
			private static readonly IntPtr NativeMethodInfoPtr_ShouldRecurseIntoEntry_Protected_Virtual_Boolean_byref_FileSystemEntry_0;

			// Token: 0x04005243 RID: 21059
			private static readonly IntPtr NativeMethodInfoPtr_ShouldIncludeEntry_Protected_Virtual_Boolean_byref_FileSystemEntry_0;
		}
	}
}
