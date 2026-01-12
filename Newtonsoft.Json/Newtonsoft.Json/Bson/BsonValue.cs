using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200014E RID: 334
	public class BsonValue : BsonToken
	{
		// Token: 0x06001103 RID: 4355 RVA: 0x00060E20 File Offset: 0x0005F020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 901444, XrefRangeEnd = 901446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BsonValue(Object value, BsonType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BsonValue>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonValue.NativeMethodInfoPtr__ctor_Public_Void_Object_BsonType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x00060E98 File Offset: 0x0005F098
		public unsafe override BsonType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BsonValue.NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x00060EF4 File Offset: 0x0005F0F4
		// Note: this type is marked as 'beforefieldinit'.
		static BsonValue()
		{
			Il2CppClassPointerStore<BsonValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Bson", "BsonValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BsonValue>.NativeClassPtr);
			BsonValue.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonValue>.NativeClassPtr, "_value");
			BsonValue.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonValue>.NativeClassPtr, "_type");
			BsonValue.NativeMethodInfoPtr__ctor_Public_Void_Object_BsonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonValue>.NativeClassPtr, 100665670);
			BsonValue.NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonValue>.NativeClassPtr, 100665671);
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00060C38 File Offset: 0x0005EE38
		public BsonValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x00060F74 File Offset: 0x0005F174
		// (set) Token: 0x06001108 RID: 4360 RVA: 0x00060FA8 File Offset: 0x0005F1A8
		public unsafe Object _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonValue.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonValue.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x00060FD0 File Offset: 0x0005F1D0
		// (set) Token: 0x0600110A RID: 4362 RVA: 0x00060FF8 File Offset: 0x0005F1F8
		public unsafe BsonType _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonValue.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonValue.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x04000D09 RID: 3337
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04000D0A RID: 3338
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04000D0B RID: 3339
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_BsonType_0;

		// Token: 0x04000D0C RID: 3340
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0;
	}
}
