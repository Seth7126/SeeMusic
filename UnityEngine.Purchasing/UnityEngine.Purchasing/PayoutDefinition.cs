using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class PayoutDefinition : Object
	{
		// Token: 0x17000019 RID: 25
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000476C File Offset: 0x0000296C
		public unsafe PayoutType type
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PayoutDefinition.NativeMethodInfoPtr_set_type_Private_set_Void_PayoutType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000047C0 File Offset: 0x000029C0
		public unsafe string subtype
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158193, XrefRangeEnd = 1158205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PayoutDefinition.NativeMethodInfoPtr_set_subtype_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000481C File Offset: 0x00002A1C
		public unsafe double quantity
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PayoutDefinition.NativeMethodInfoPtr_set_quantity_Private_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00004870 File Offset: 0x00002A70
		public unsafe string data
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158205, XrefRangeEnd = 1158217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PayoutDefinition.NativeMethodInfoPtr_set_data_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000048CC File Offset: 0x00002ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158217, XrefRangeEnd = 1158223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PayoutDefinition()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PayoutDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004918 File Offset: 0x00002B18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158273, RefRangeEnd = 1158274, XrefRangeStart = 1158223, XrefRangeEnd = 1158273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PayoutDefinition(string typeString, string subtype, double quantity, string data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(subtype);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PayoutDefinition.NativeMethodInfoPtr__ctor_Public_Void_String_String_Double_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000049C0 File Offset: 0x00002BC0
		// Note: this type is marked as 'beforefieldinit'.
		static PayoutDefinition()
		{
			Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "PayoutDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr);
			PayoutDefinition.NativeFieldInfoPtr_m_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, "m_Type");
			PayoutDefinition.NativeFieldInfoPtr_m_Subtype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, "m_Subtype");
			PayoutDefinition.NativeFieldInfoPtr_m_Quantity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, "m_Quantity");
			PayoutDefinition.NativeFieldInfoPtr_m_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, "m_Data");
			PayoutDefinition.NativeMethodInfoPtr_set_type_Private_set_Void_PayoutType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, 100663357);
			PayoutDefinition.NativeMethodInfoPtr_set_subtype_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, 100663358);
			PayoutDefinition.NativeMethodInfoPtr_set_quantity_Private_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, 100663359);
			PayoutDefinition.NativeMethodInfoPtr_set_data_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, 100663360);
			PayoutDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, 100663361);
			PayoutDefinition.NativeMethodInfoPtr__ctor_Public_Void_String_String_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PayoutDefinition>.NativeClassPtr, 100663362);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000027B0 File Offset: 0x000009B0
		public PayoutDefinition(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004AB8 File Offset: 0x00002CB8
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004AE0 File Offset: 0x00002CE0
		public unsafe PayoutType m_Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Type)) = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004B04 File Offset: 0x00002D04
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004B2D File Offset: 0x00002D2D
		public unsafe string m_Subtype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Subtype);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Subtype), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004B54 File Offset: 0x00002D54
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004B7C File Offset: 0x00002D7C
		public unsafe double m_Quantity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Quantity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Quantity)) = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004BA0 File Offset: 0x00002DA0
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004BC9 File Offset: 0x00002DC9
		public unsafe string m_Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Data);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PayoutDefinition.NativeFieldInfoPtr_m_Data), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_m_Type;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr_m_Subtype;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_m_Quantity;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_m_Data;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_set_type_Private_set_Void_PayoutType_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_set_subtype_Private_set_Void_String_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_set_quantity_Private_set_Void_Double_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_set_data_Private_set_Void_String_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Double_String_0;
	}
}
