using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse
{
	// Token: 0x0200007A RID: 122
	public class ParsePushNotificationEventArgs : EventArgs
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x00018D9C File Offset: 0x00016F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014227, XrefRangeEnd = 1014237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePushNotificationEventArgs(IDictionary<string, Object> payload)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushNotificationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00018E00 File Offset: 0x00017000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014237, XrefRangeEnd = 1014250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePushNotificationEventArgs(string stringPayload)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringPayload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushNotificationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00018E64 File Offset: 0x00017064
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00018EBC File Offset: 0x000170BC
		public unsafe IDictionary<string, Object> Payload
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushNotificationEventArgs.NativeMethodInfoPtr_get_Payload_Public_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushNotificationEventArgs.NativeMethodInfoPtr_set_Payload_Internal_set_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00018F18 File Offset: 0x00017118
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00018F64 File Offset: 0x00017164
		public unsafe string StringPayload
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushNotificationEventArgs.NativeMethodInfoPtr_get_StringPayload_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushNotificationEventArgs.NativeMethodInfoPtr_set_StringPayload_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00018FC0 File Offset: 0x000171C0
		// Note: this type is marked as 'beforefieldinit'.
		static ParsePushNotificationEventArgs()
		{
			Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParsePushNotificationEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr);
			ParsePushNotificationEventArgs.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, "<Payload>k__BackingField");
			ParsePushNotificationEventArgs.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, "<StringPayload>k__BackingField");
			ParsePushNotificationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, 100663837);
			ParsePushNotificationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, 100663838);
			ParsePushNotificationEventArgs.NativeMethodInfoPtr_get_Payload_Public_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, 100663839);
			ParsePushNotificationEventArgs.NativeMethodInfoPtr_set_Payload_Internal_set_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, 100663840);
			ParsePushNotificationEventArgs.NativeMethodInfoPtr_get_StringPayload_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, 100663841);
			ParsePushNotificationEventArgs.NativeMethodInfoPtr_set_StringPayload_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushNotificationEventArgs>.NativeClassPtr, 100663842);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00009018 File Offset: 0x00007218
		public ParsePushNotificationEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00019090 File Offset: 0x00017290
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x000190C4 File Offset: 0x000172C4
		public unsafe IDictionary<string, Object> field_Private_IDictionary_2_String_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushNotificationEventArgs.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushNotificationEventArgs.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x000190EC File Offset: 0x000172EC
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00019115 File Offset: 0x00017315
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushNotificationEventArgs.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushNotificationEventArgs.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_get_Payload_Public_get_IDictionary_2_String_Object_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_set_Payload_Internal_set_Void_IDictionary_2_String_Object_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_get_StringPayload_Public_get_String_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_set_StringPayload_Internal_set_Void_String_0;
	}
}
