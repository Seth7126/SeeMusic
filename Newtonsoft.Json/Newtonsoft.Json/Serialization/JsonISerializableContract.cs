using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E0 RID: 224
	public class JsonISerializableContract : JsonContainerContract
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00037DF4 File Offset: 0x00035FF4
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x00037E4C File Offset: 0x0003604C
		public unsafe ObjectConstructor<Object> ISerializableCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonISerializableContract.NativeMethodInfoPtr_get_ISerializableCreator_Public_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonISerializableContract.NativeMethodInfoPtr_set_ISerializableCreator_Public_set_Void_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00037EA8 File Offset: 0x000360A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890689, RefRangeEnd = 890690, XrefRangeStart = 890688, XrefRangeEnd = 890689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonISerializableContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonISerializableContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00037F0C File Offset: 0x0003610C
		// Note: this type is marked as 'beforefieldinit'.
		static JsonISerializableContract()
		{
			Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonISerializableContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr);
			JsonISerializableContract.NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr, "<ISerializableCreator>k__BackingField");
			JsonISerializableContract.NativeMethodInfoPtr_get_ISerializableCreator_Public_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr, 100664563);
			JsonISerializableContract.NativeMethodInfoPtr_set_ISerializableCreator_Public_set_Void_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr, 100664564);
			JsonISerializableContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonISerializableContract>.NativeClassPtr, 100664565);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00033B4C File Offset: 0x00031D4C
		public JsonISerializableContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x00037F8C File Offset: 0x0003618C
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x00037FC0 File Offset: 0x000361C0
		public unsafe ObjectConstructor<Object> field_Private_ObjectConstructor_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonISerializableContract.NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonISerializableContract.NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_get_ISerializableCreator_Public_get_ObjectConstructor_1_Object_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_set_ISerializableCreator_Public_set_Void_ObjectConstructor_1_Object_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
