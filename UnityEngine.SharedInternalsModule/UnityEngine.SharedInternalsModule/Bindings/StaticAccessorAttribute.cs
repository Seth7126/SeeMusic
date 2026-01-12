using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Bindings
{
	// Token: 0x02000018 RID: 24
	public class StaticAccessorAttribute : Attribute
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x0600009B RID: 155 RVA: 0x000042EC File Offset: 0x000024EC
		public unsafe string Name
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticAccessorAttribute.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00004348 File Offset: 0x00002548
		public unsafe StaticAccessorType Type
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticAccessorAttribute.NativeMethodInfoPtr_set_Type_Public_set_Void_StaticAccessorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000439C File Offset: 0x0000259C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StaticAccessorAttribute(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticAccessorAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004400 File Offset: 0x00002600
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 778604, RefRangeEnd = 778609, XrefRangeStart = 778604, XrefRangeEnd = 778609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StaticAccessorAttribute(string name, StaticAccessorType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticAccessorAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_StaticAccessorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004478 File Offset: 0x00002678
		// Note: this type is marked as 'beforefieldinit'.
		static StaticAccessorAttribute()
		{
			Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SharedInternalsModule.dll", "UnityEngine.Bindings", "StaticAccessorAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr);
			StaticAccessorAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr, "<Name>k__BackingField");
			StaticAccessorAttribute.NativeFieldInfoPtr_field_Private_StaticAccessorType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr, "<Type>k__BackingField");
			StaticAccessorAttribute.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr, 100663348);
			StaticAccessorAttribute.NativeMethodInfoPtr_set_Type_Public_set_Void_StaticAccessorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr, 100663349);
			StaticAccessorAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr, 100663350);
			StaticAccessorAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_StaticAccessorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticAccessorAttribute>.NativeClassPtr, 100663351);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002160 File Offset: 0x00000360
		public StaticAccessorAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004520 File Offset: 0x00002720
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004549 File Offset: 0x00002749
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticAccessorAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticAccessorAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004570 File Offset: 0x00002770
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00004598 File Offset: 0x00002798
		public unsafe StaticAccessorType field_Private_StaticAccessorType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticAccessorAttribute.NativeFieldInfoPtr_field_Private_StaticAccessorType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticAccessorAttribute.NativeFieldInfoPtr_field_Private_StaticAccessorType_0)) = value;
			}
		}

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StaticAccessorType_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Public_set_Void_StaticAccessorType_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_StaticAccessorType_0;
	}
}
