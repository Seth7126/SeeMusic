using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200015F RID: 351
	public class KeySequence : Object
	{
		// Token: 0x06001BB3 RID: 7091 RVA: 0x000993B4 File Offset: 0x000975B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523446, XrefRangeEnd = 523451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeySequence(int dim, int line, int col)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeySequence>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dim;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref line;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref col;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySequence.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x00099438 File Offset: 0x00097638
		public unsafe int PosLine
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySequence.NativeMethodInfoPtr_get_PosLine_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x00099488 File Offset: 0x00097688
		public unsafe int PosCol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySequence.NativeMethodInfoPtr_get_PosCol_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008FC RID: 2300
		public unsafe Object this[int index]
		{
			[CallerCount(124)]
			[CachedScanResults(RefRangeStart = 523451, RefRangeEnd = 523575, XrefRangeStart = 523451, XrefRangeEnd = 523451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySequence.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 523586, RefRangeEnd = 523591, XrefRangeStart = 523575, XrefRangeEnd = 523586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySequence.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000995AC File Offset: 0x000977AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 523592, RefRangeEnd = 523598, XrefRangeStart = 523591, XrefRangeEnd = 523592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsQualified()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySequence.NativeMethodInfoPtr_IsQualified_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000995FC File Offset: 0x000977FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523598, XrefRangeEnd = 523619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeySequence.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x00099658 File Offset: 0x00097858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523619, XrefRangeEnd = 523624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeySequence.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000996CC File Offset: 0x000978CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523624, XrefRangeEnd = 523636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeySequence.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00099724 File Offset: 0x00097924
		// Note: this type is marked as 'beforefieldinit'.
		static KeySequence()
		{
			Il2CppClassPointerStore<KeySequence>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "KeySequence");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeySequence>.NativeClassPtr);
			KeySequence.NativeFieldInfoPtr_ks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, "ks");
			KeySequence.NativeFieldInfoPtr_dim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, "dim");
			KeySequence.NativeFieldInfoPtr_hashcode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, "hashcode");
			KeySequence.NativeFieldInfoPtr_posline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, "posline");
			KeySequence.NativeFieldInfoPtr_poscol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, "poscol");
			KeySequence.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667151);
			KeySequence.NativeMethodInfoPtr_get_PosLine_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667152);
			KeySequence.NativeMethodInfoPtr_get_PosCol_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667153);
			KeySequence.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667154);
			KeySequence.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667155);
			KeySequence.NativeMethodInfoPtr_IsQualified_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667156);
			KeySequence.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667157);
			KeySequence.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667158);
			KeySequence.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySequence>.NativeClassPtr, 100667159);
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x000021EC File Offset: 0x000003EC
		public KeySequence(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x0009986C File Offset: 0x00097A6C
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x000998A0 File Offset: 0x00097AA0
		public unsafe Il2CppReferenceArray<TypedObject> ks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_ks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TypedObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_ks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x000998C8 File Offset: 0x00097AC8
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x000998F0 File Offset: 0x00097AF0
		public unsafe int dim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_dim);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_dim)) = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00099914 File Offset: 0x00097B14
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x0009993C File Offset: 0x00097B3C
		public unsafe int hashcode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_hashcode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_hashcode)) = value;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x00099960 File Offset: 0x00097B60
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x00099988 File Offset: 0x00097B88
		public unsafe int posline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_posline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_posline)) = value;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x000999AC File Offset: 0x00097BAC
		// (set) Token: 0x06001BC7 RID: 7111 RVA: 0x000999D4 File Offset: 0x00097BD4
		public unsafe int poscol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_poscol);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySequence.NativeFieldInfoPtr_poscol)) = value;
			}
		}

		// Token: 0x04001655 RID: 5717
		private static readonly IntPtr NativeFieldInfoPtr_ks;

		// Token: 0x04001656 RID: 5718
		private static readonly IntPtr NativeFieldInfoPtr_dim;

		// Token: 0x04001657 RID: 5719
		private static readonly IntPtr NativeFieldInfoPtr_hashcode;

		// Token: 0x04001658 RID: 5720
		private static readonly IntPtr NativeFieldInfoPtr_posline;

		// Token: 0x04001659 RID: 5721
		private static readonly IntPtr NativeFieldInfoPtr_poscol;

		// Token: 0x0400165A RID: 5722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_0;

		// Token: 0x0400165B RID: 5723
		private static readonly IntPtr NativeMethodInfoPtr_get_PosLine_Public_get_Int32_0;

		// Token: 0x0400165C RID: 5724
		private static readonly IntPtr NativeMethodInfoPtr_get_PosCol_Public_get_Int32_0;

		// Token: 0x0400165D RID: 5725
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0;

		// Token: 0x0400165E RID: 5726
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Object_0;

		// Token: 0x0400165F RID: 5727
		private static readonly IntPtr NativeMethodInfoPtr_IsQualified_Internal_Boolean_0;

		// Token: 0x04001660 RID: 5728
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001661 RID: 5729
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001662 RID: 5730
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
