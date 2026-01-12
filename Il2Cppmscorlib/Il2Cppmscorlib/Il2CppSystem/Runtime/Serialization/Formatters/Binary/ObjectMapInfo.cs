using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000501 RID: 1281
	public sealed class ObjectMapInfo : Object
	{
		// Token: 0x06003E83 RID: 16003 RVA: 0x00155D20 File Offset: 0x00153F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331167, XrefRangeEnd = 1331170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectMapInfo(int objectId, int numMembers, Il2CppStringArray memberNames, Il2CppReferenceArray<Type> memberTypes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numMembers;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectMapInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Il2CppStringArray_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x00155DC0 File Offset: 0x00153FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331170, XrefRangeEnd = 1331171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool isCompatible(int numMembers, Il2CppStringArray memberNames, Il2CppReferenceArray<Type> memberTypes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numMembers;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectMapInfo.NativeMethodInfoPtr_isCompatible_Internal_Boolean_Int32_Il2CppStringArray_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x00155E54 File Offset: 0x00154054
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectMapInfo()
		{
			Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ObjectMapInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr);
			ObjectMapInfo.NativeFieldInfoPtr_objectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr, "objectId");
			ObjectMapInfo.NativeFieldInfoPtr_numMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr, "numMembers");
			ObjectMapInfo.NativeFieldInfoPtr_memberNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr, "memberNames");
			ObjectMapInfo.NativeFieldInfoPtr_memberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr, "memberTypes");
			ObjectMapInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Il2CppStringArray_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr, 100671787);
			ObjectMapInfo.NativeMethodInfoPtr_isCompatible_Internal_Boolean_Int32_Il2CppStringArray_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectMapInfo>.NativeClassPtr, 100671788);
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectMapInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06003E87 RID: 16007 RVA: 0x00155EFC File Offset: 0x001540FC
		// (set) Token: 0x06003E88 RID: 16008 RVA: 0x00155F24 File Offset: 0x00154124
		public unsafe int objectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_objectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_objectId)) = value;
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06003E89 RID: 16009 RVA: 0x00155F48 File Offset: 0x00154148
		// (set) Token: 0x06003E8A RID: 16010 RVA: 0x00155F70 File Offset: 0x00154170
		public unsafe int numMembers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_numMembers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_numMembers)) = value;
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06003E8B RID: 16011 RVA: 0x00155F94 File Offset: 0x00154194
		// (set) Token: 0x06003E8C RID: 16012 RVA: 0x00155FC8 File Offset: 0x001541C8
		public unsafe Il2CppStringArray memberNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_memberNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_memberNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06003E8D RID: 16013 RVA: 0x00155FF0 File Offset: 0x001541F0
		// (set) Token: 0x06003E8E RID: 16014 RVA: 0x00156024 File Offset: 0x00154224
		public unsafe Il2CppReferenceArray<Type> memberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_memberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectMapInfo.NativeFieldInfoPtr_memberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040034D0 RID: 13520
		private static readonly IntPtr NativeFieldInfoPtr_objectId;

		// Token: 0x040034D1 RID: 13521
		private static readonly IntPtr NativeFieldInfoPtr_numMembers;

		// Token: 0x040034D2 RID: 13522
		private static readonly IntPtr NativeFieldInfoPtr_memberNames;

		// Token: 0x040034D3 RID: 13523
		private static readonly IntPtr NativeFieldInfoPtr_memberTypes;

		// Token: 0x040034D4 RID: 13524
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Il2CppStringArray_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040034D5 RID: 13525
		private static readonly IntPtr NativeMethodInfoPtr_isCompatible_Internal_Boolean_Int32_Il2CppStringArray_Il2CppReferenceArray_1_Type_0;
	}
}
