using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000027 RID: 39
	public class ContentRangeHeaderValue : Object
	{
		// Token: 0x06000243 RID: 579 RVA: 0x0000C878 File Offset: 0x0000AA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129411, XrefRangeEnd = 1129416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContentRangeHeaderValue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000C910 File Offset: 0x0000AB10
		public unsafe Nullable<long> From
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_get_From_Public_get_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_set_From_Private_set_Void_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000C970 File Offset: 0x0000AB70
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000C9BC File Offset: 0x0000ABBC
		public unsafe Nullable<long> Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_get_Length_Public_get_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_set_Length_Private_set_Void_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000CA1C File Offset: 0x0000AC1C
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000CA68 File Offset: 0x0000AC68
		public unsafe Nullable<long> To
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_get_To_Public_get_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_set_To_Private_set_Void_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		public unsafe string Unit
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_get_Unit_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000CB14 File Offset: 0x0000AD14
		[CallerCount(107)]
		[CachedScanResults(RefRangeStart = 276925, RefRangeEnd = 277032, XrefRangeStart = 276925, XrefRangeEnd = 277032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000CB6C File Offset: 0x0000AD6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129416, XrefRangeEnd = 1129421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentRangeHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129421, XrefRangeEnd = 1129429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentRangeHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000CC3C File Offset: 0x0000AE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129429, XrefRangeEnd = 1129496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, out ContentRangeHeaderValue parsedValue)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ContentRangeHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_ContentRangeHeaderValue_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsedValue = ((intPtr4 == 0) ? null : new ContentRangeHeaderValue(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129496, XrefRangeEnd = 1129536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentRangeHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000CD1C File Offset: 0x0000AF1C
		// Note: this type is marked as 'beforefieldinit'.
		static ContentRangeHeaderValue()
		{
			Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "ContentRangeHeaderValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr);
			ContentRangeHeaderValue.NativeFieldInfoPtr_unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, "unit");
			ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, "<From>k__BackingField");
			ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, "<Length>k__BackingField");
			ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, "<To>k__BackingField");
			ContentRangeHeaderValue.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663518);
			ContentRangeHeaderValue.NativeMethodInfoPtr_get_From_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663519);
			ContentRangeHeaderValue.NativeMethodInfoPtr_set_From_Private_set_Void_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663520);
			ContentRangeHeaderValue.NativeMethodInfoPtr_get_Length_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663521);
			ContentRangeHeaderValue.NativeMethodInfoPtr_set_Length_Private_set_Void_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663522);
			ContentRangeHeaderValue.NativeMethodInfoPtr_get_To_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663523);
			ContentRangeHeaderValue.NativeMethodInfoPtr_set_To_Private_set_Void_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663524);
			ContentRangeHeaderValue.NativeMethodInfoPtr_get_Unit_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663525);
			ContentRangeHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663526);
			ContentRangeHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663527);
			ContentRangeHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663528);
			ContentRangeHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_ContentRangeHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663529);
			ContentRangeHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentRangeHeaderValue>.NativeClassPtr, 100663530);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002823 File Offset: 0x00000A23
		public ContentRangeHeaderValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000CEC9 File Offset: 0x0000B0C9
		public unsafe string unit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_unit);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_unit), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000CF22 File Offset: 0x0000B122
		public Nullable<long> field_Private_Nullable_1_Int64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_0);
				return new Nullable<long>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000CF58 File Offset: 0x0000B158
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000CF8A File Offset: 0x0000B18A
		public Nullable<long> field_Private_Nullable_1_Int64_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_1);
				return new Nullable<long>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000CFF2 File Offset: 0x0000B1F2
		public Nullable<long> field_Private_Nullable_1_Int64_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_2);
				return new Nullable<long>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentRangeHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_Int64_2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeFieldInfoPtr_unit;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int64_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int64_1;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int64_2;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_get_From_Public_get_Nullable_1_Int64_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_set_From_Private_set_Void_Nullable_1_Int64_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Nullable_1_Int64_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_set_Length_Private_set_Void_Nullable_1_Int64_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_get_To_Public_get_Nullable_1_Int64_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_set_To_Private_set_Void_Nullable_1_Int64_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_get_Unit_Public_get_String_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_ContentRangeHeaderValue_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
