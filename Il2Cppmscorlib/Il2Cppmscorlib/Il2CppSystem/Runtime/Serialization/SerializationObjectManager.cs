using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004BE RID: 1214
	public sealed class SerializationObjectManager : Object
	{
		// Token: 0x06003A9E RID: 15006 RVA: 0x00143824 File Offset: 0x00141A24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327095, RefRangeEnd = 1327097, XrefRangeStart = 1327085, XrefRangeEnd = 1327095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationObjectManager(StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationObjectManager.NativeMethodInfoPtr__ctor_Public_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x0014388C File Offset: 0x00141A8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327116, RefRangeEnd = 1327117, XrefRangeStart = 1327097, XrefRangeEnd = 1327116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterObject(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationObjectManager.NativeMethodInfoPtr_RegisterObject_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x001438E8 File Offset: 0x00141AE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327117, RefRangeEnd = 1327118, XrefRangeStart = 1327117, XrefRangeEnd = 1327117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseOnSerializedEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationObjectManager.NativeMethodInfoPtr_RaiseOnSerializedEvent_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003AA1 RID: 15009 RVA: 0x0014392C File Offset: 0x00141B2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327118, XrefRangeEnd = 1327126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddOnSerialized(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationObjectManager.NativeMethodInfoPtr_AddOnSerialized_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x00143988 File Offset: 0x00141B88
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationObjectManager()
		{
			Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationObjectManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr);
			SerializationObjectManager.NativeFieldInfoPtr__objectSeenTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, "_objectSeenTable");
			SerializationObjectManager.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, "_context");
			SerializationObjectManager.NativeFieldInfoPtr__onSerializedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, "_onSerializedHandler");
			SerializationObjectManager.NativeMethodInfoPtr__ctor_Public_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, 100671399);
			SerializationObjectManager.NativeMethodInfoPtr_RegisterObject_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, 100671400);
			SerializationObjectManager.NativeMethodInfoPtr_RaiseOnSerializedEvent_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, 100671401);
			SerializationObjectManager.NativeMethodInfoPtr_AddOnSerialized_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationObjectManager>.NativeClassPtr, 100671402);
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x0000215C File Offset: 0x0000035C
		public SerializationObjectManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x00143A44 File Offset: 0x00141C44
		// (set) Token: 0x06003AA5 RID: 15013 RVA: 0x00143A78 File Offset: 0x00141C78
		public unsafe Dictionary<Object, Object> _objectSeenTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationObjectManager.NativeFieldInfoPtr__objectSeenTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationObjectManager.NativeFieldInfoPtr__objectSeenTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x00143AA0 File Offset: 0x00141CA0
		// (set) Token: 0x06003AA7 RID: 15015 RVA: 0x00143AD2 File Offset: 0x00141CD2
		public StreamingContext _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationObjectManager.NativeFieldInfoPtr__context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationObjectManager.NativeFieldInfoPtr__context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003AA8 RID: 15016 RVA: 0x00143B08 File Offset: 0x00141D08
		// (set) Token: 0x06003AA9 RID: 15017 RVA: 0x00143B3C File Offset: 0x00141D3C
		public unsafe SerializationEventHandler _onSerializedHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationObjectManager.NativeFieldInfoPtr__onSerializedHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationObjectManager.NativeFieldInfoPtr__onSerializedHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040031D2 RID: 12754
		private static readonly IntPtr NativeFieldInfoPtr__objectSeenTable;

		// Token: 0x040031D3 RID: 12755
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x040031D4 RID: 12756
		private static readonly IntPtr NativeFieldInfoPtr__onSerializedHandler;

		// Token: 0x040031D5 RID: 12757
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StreamingContext_0;

		// Token: 0x040031D6 RID: 12758
		private static readonly IntPtr NativeMethodInfoPtr_RegisterObject_Public_Void_Object_0;

		// Token: 0x040031D7 RID: 12759
		private static readonly IntPtr NativeMethodInfoPtr_RaiseOnSerializedEvent_Public_Void_0;

		// Token: 0x040031D8 RID: 12760
		private static readonly IntPtr NativeMethodInfoPtr_AddOnSerialized_Private_Void_Object_0;
	}
}
