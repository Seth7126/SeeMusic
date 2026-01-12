using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x0200005D RID: 93
	public class ViaHeaderValue : Object
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00017C4C File Offset: 0x00015E4C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ViaHeaderValue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00017C98 File Offset: 0x00015E98
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00017CE4 File Offset: 0x00015EE4
		public unsafe string Comment
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_get_Comment_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_set_Comment_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00017D40 File Offset: 0x00015F40
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00017D8C File Offset: 0x00015F8C
		public unsafe string ProtocolName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_get_ProtocolName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_set_ProtocolName_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00017DE8 File Offset: 0x00015FE8
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00017E34 File Offset: 0x00016034
		public unsafe string ProtocolVersion
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_get_ProtocolVersion_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_set_ProtocolVersion_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00017E90 File Offset: 0x00016090
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00017EDC File Offset: 0x000160DC
		public unsafe string ReceivedBy
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_get_ReceivedBy_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_set_ReceivedBy_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00017F38 File Offset: 0x00016138
		[CallerCount(107)]
		[CachedScanResults(RefRangeStart = 276925, RefRangeEnd = 277032, XrefRangeStart = 276925, XrefRangeEnd = 277032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00017F90 File Offset: 0x00016190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131837, XrefRangeEnd = 1131843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViaHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00018004 File Offset: 0x00016204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131843, XrefRangeEnd = 1131848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViaHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00018060 File Offset: 0x00016260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131848, XrefRangeEnd = 1131857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, int minimalCount, out List<ViaHeaderValue> result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimalCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_String_Int32_byref_List_1_ViaHeaderValue_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new List(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000180FC File Offset: 0x000162FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131857, XrefRangeEnd = 1131895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseElement(Lexer lexer, out ViaHeaderValue parsedValue, out Token t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lexer);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ViaHeaderValue.NativeMethodInfoPtr_TryParseElement_Private_Static_Boolean_Lexer_byref_ViaHeaderValue_byref_Token_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsedValue = ((intPtr4 == 0) ? null : new ViaHeaderValue(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00018198 File Offset: 0x00016398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131895, XrefRangeEnd = 1131920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViaHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000181F0 File Offset: 0x000163F0
		// Note: this type is marked as 'beforefieldinit'.
		static ViaHeaderValue()
		{
			Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "ViaHeaderValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr);
			ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, "<Comment>k__BackingField");
			ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, "<ProtocolName>k__BackingField");
			ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, "<ProtocolVersion>k__BackingField");
			ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, "<ReceivedBy>k__BackingField");
			ViaHeaderValue.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663818);
			ViaHeaderValue.NativeMethodInfoPtr_get_Comment_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663819);
			ViaHeaderValue.NativeMethodInfoPtr_set_Comment_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663820);
			ViaHeaderValue.NativeMethodInfoPtr_get_ProtocolName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663821);
			ViaHeaderValue.NativeMethodInfoPtr_set_ProtocolName_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663822);
			ViaHeaderValue.NativeMethodInfoPtr_get_ProtocolVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663823);
			ViaHeaderValue.NativeMethodInfoPtr_set_ProtocolVersion_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663824);
			ViaHeaderValue.NativeMethodInfoPtr_get_ReceivedBy_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663825);
			ViaHeaderValue.NativeMethodInfoPtr_set_ReceivedBy_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663826);
			ViaHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663827);
			ViaHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663828);
			ViaHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663829);
			ViaHeaderValue.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_String_Int32_byref_List_1_ViaHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663830);
			ViaHeaderValue.NativeMethodInfoPtr_TryParseElement_Private_Static_Boolean_Lexer_byref_ViaHeaderValue_byref_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663831);
			ViaHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViaHeaderValue>.NativeClassPtr, 100663832);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00002823 File Offset: 0x00000A23
		public ViaHeaderValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001839C File Offset: 0x0001659C
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000183C5 File Offset: 0x000165C5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000183EC File Offset: 0x000165EC
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00018415 File Offset: 0x00016615
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0001843C File Offset: 0x0001663C
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x00018465 File Offset: 0x00016665
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001848C File Offset: 0x0001668C
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000184B5 File Offset: 0x000166B5
		public unsafe string field_Private_String_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViaHeaderValue.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_get_Comment_Public_get_String_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_set_Comment_Private_set_Void_String_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_get_ProtocolName_Public_get_String_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_set_ProtocolName_Private_set_Void_String_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_get_ProtocolVersion_Public_get_String_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_set_ProtocolVersion_Private_set_Void_String_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_get_ReceivedBy_Public_get_String_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_set_ReceivedBy_Private_set_Void_String_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_String_Int32_byref_List_1_ViaHeaderValue_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_TryParseElement_Private_Static_Boolean_Lexer_byref_ViaHeaderValue_byref_Token_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
