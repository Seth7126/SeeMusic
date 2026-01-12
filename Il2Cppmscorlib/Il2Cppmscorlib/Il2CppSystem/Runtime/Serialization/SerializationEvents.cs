using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004BB RID: 1211
	public sealed class SerializationEvents : Object
	{
		// Token: 0x06003A7D RID: 14973 RVA: 0x00142DF8 File Offset: 0x00140FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326917, XrefRangeEnd = 1326941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationEvents(Type t)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x00142E5C File Offset: 0x0014105C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1326965, RefRangeEnd = 1326973, XrefRangeStart = 1326941, XrefRangeEnd = 1326965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MethodInfo> GetMethodsWithAttribute(Type attribute, Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_GetMethodsWithAttribute_Private_List_1_MethodInfo_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MethodInfo>>(intPtr3) : null;
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003A7F RID: 14975 RVA: 0x00142EE4 File Offset: 0x001410E4
		public unsafe bool HasOnSerializingEvents
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_get_HasOnSerializingEvents_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x00142F34 File Offset: 0x00141134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326973, XrefRangeEnd = 1326974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnSerializing(Object obj, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_InvokeOnSerializing_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x00142FAC File Offset: 0x001411AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326974, XrefRangeEnd = 1326975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnDeserializing(Object obj, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_InvokeOnDeserializing_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x00143024 File Offset: 0x00141224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326975, XrefRangeEnd = 1326976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnDeserialized(Object obj, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_InvokeOnDeserialized_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x0014309C File Offset: 0x0014129C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326976, XrefRangeEnd = 1326977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationEventHandler AddOnSerialized(Object obj, SerializationEventHandler handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_AddOnSerialized_Internal_SerializationEventHandler_Object_SerializationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationEventHandler>(intPtr3) : null;
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x00143124 File Offset: 0x00141324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326977, XrefRangeEnd = 1326978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationEventHandler AddOnDeserialized(Object obj, SerializationEventHandler handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_AddOnDeserialized_Internal_SerializationEventHandler_Object_SerializationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationEventHandler>(intPtr3) : null;
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x001431AC File Offset: 0x001413AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326978, XrefRangeEnd = 1326979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnDelegate(Object obj, StreamingContext context, List<MethodInfo> methods)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methods);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_InvokeOnDelegate_Private_Static_Void_Object_StreamingContext_List_1_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x0014322C File Offset: 0x0014142C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1327004, RefRangeEnd = 1327017, XrefRangeStart = 1326979, XrefRangeEnd = 1327004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SerializationEventHandler AddOnDelegate(Object obj, SerializationEventHandler handler, List<MethodInfo> methods)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methods);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEvents.NativeMethodInfoPtr_AddOnDelegate_Private_Static_SerializationEventHandler_Object_SerializationEventHandler_List_1_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationEventHandler>(intPtr3) : null;
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x001432BC File Offset: 0x001414BC
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationEvents()
		{
			Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr);
			SerializationEvents.NativeFieldInfoPtr__onSerializingMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, "_onSerializingMethods");
			SerializationEvents.NativeFieldInfoPtr__onSerializedMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, "_onSerializedMethods");
			SerializationEvents.NativeFieldInfoPtr__onDeserializingMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, "_onDeserializingMethods");
			SerializationEvents.NativeFieldInfoPtr__onDeserializedMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, "_onDeserializedMethods");
			SerializationEvents.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671384);
			SerializationEvents.NativeMethodInfoPtr_GetMethodsWithAttribute_Private_List_1_MethodInfo_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671385);
			SerializationEvents.NativeMethodInfoPtr_get_HasOnSerializingEvents_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671386);
			SerializationEvents.NativeMethodInfoPtr_InvokeOnSerializing_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671387);
			SerializationEvents.NativeMethodInfoPtr_InvokeOnDeserializing_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671388);
			SerializationEvents.NativeMethodInfoPtr_InvokeOnDeserialized_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671389);
			SerializationEvents.NativeMethodInfoPtr_AddOnSerialized_Internal_SerializationEventHandler_Object_SerializationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671390);
			SerializationEvents.NativeMethodInfoPtr_AddOnDeserialized_Internal_SerializationEventHandler_Object_SerializationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671391);
			SerializationEvents.NativeMethodInfoPtr_InvokeOnDelegate_Private_Static_Void_Object_StreamingContext_List_1_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671392);
			SerializationEvents.NativeMethodInfoPtr_AddOnDelegate_Private_Static_SerializationEventHandler_Object_SerializationEventHandler_List_1_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEvents>.NativeClassPtr, 100671393);
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x0000215C File Offset: 0x0000035C
		public SerializationEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06003A89 RID: 14985 RVA: 0x00143404 File Offset: 0x00141604
		// (set) Token: 0x06003A8A RID: 14986 RVA: 0x00143438 File Offset: 0x00141638
		public unsafe List<MethodInfo> _onSerializingMethods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onSerializingMethods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onSerializingMethods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06003A8B RID: 14987 RVA: 0x00143460 File Offset: 0x00141660
		// (set) Token: 0x06003A8C RID: 14988 RVA: 0x00143494 File Offset: 0x00141694
		public unsafe List<MethodInfo> _onSerializedMethods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onSerializedMethods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onSerializedMethods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06003A8D RID: 14989 RVA: 0x001434BC File Offset: 0x001416BC
		// (set) Token: 0x06003A8E RID: 14990 RVA: 0x001434F0 File Offset: 0x001416F0
		public unsafe List<MethodInfo> _onDeserializingMethods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onDeserializingMethods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onDeserializingMethods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06003A8F RID: 14991 RVA: 0x00143518 File Offset: 0x00141718
		// (set) Token: 0x06003A90 RID: 14992 RVA: 0x0014354C File Offset: 0x0014174C
		public unsafe List<MethodInfo> _onDeserializedMethods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onDeserializedMethods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEvents.NativeFieldInfoPtr__onDeserializedMethods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040031BE RID: 12734
		private static readonly IntPtr NativeFieldInfoPtr__onSerializingMethods;

		// Token: 0x040031BF RID: 12735
		private static readonly IntPtr NativeFieldInfoPtr__onSerializedMethods;

		// Token: 0x040031C0 RID: 12736
		private static readonly IntPtr NativeFieldInfoPtr__onDeserializingMethods;

		// Token: 0x040031C1 RID: 12737
		private static readonly IntPtr NativeFieldInfoPtr__onDeserializedMethods;

		// Token: 0x040031C2 RID: 12738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;

		// Token: 0x040031C3 RID: 12739
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodsWithAttribute_Private_List_1_MethodInfo_Type_Type_0;

		// Token: 0x040031C4 RID: 12740
		private static readonly IntPtr NativeMethodInfoPtr_get_HasOnSerializingEvents_Internal_get_Boolean_0;

		// Token: 0x040031C5 RID: 12741
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnSerializing_Internal_Void_Object_StreamingContext_0;

		// Token: 0x040031C6 RID: 12742
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnDeserializing_Internal_Void_Object_StreamingContext_0;

		// Token: 0x040031C7 RID: 12743
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnDeserialized_Internal_Void_Object_StreamingContext_0;

		// Token: 0x040031C8 RID: 12744
		private static readonly IntPtr NativeMethodInfoPtr_AddOnSerialized_Internal_SerializationEventHandler_Object_SerializationEventHandler_0;

		// Token: 0x040031C9 RID: 12745
		private static readonly IntPtr NativeMethodInfoPtr_AddOnDeserialized_Internal_SerializationEventHandler_Object_SerializationEventHandler_0;

		// Token: 0x040031CA RID: 12746
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnDelegate_Private_Static_Void_Object_StreamingContext_List_1_MethodInfo_0;

		// Token: 0x040031CB RID: 12747
		private static readonly IntPtr NativeMethodInfoPtr_AddOnDelegate_Private_Static_SerializationEventHandler_Object_SerializationEventHandler_List_1_MethodInfo_0;
	}
}
