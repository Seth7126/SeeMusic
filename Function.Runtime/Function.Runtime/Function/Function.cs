using System;
using Function.Graph;
using Function.Services;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Function
{
	// Token: 0x02000006 RID: 6
	public sealed class Function : Object
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000023F4 File Offset: 0x000005F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139945, XrefRangeEnd = 1139956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Function(string accessKey = null, string url = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Function>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Function.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002470 File Offset: 0x00000670
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1139990, RefRangeEnd = 1139992, XrefRangeStart = 1139956, XrefRangeEnd = 1139990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Function(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Function>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Function.NativeMethodInfoPtr__ctor_Public_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024D4 File Offset: 0x000006D4
		// Note: this type is marked as 'beforefieldinit'.
		static Function()
		{
			Il2CppClassPointerStore<Function>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function", "Function");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Function>.NativeClassPtr);
			Function.NativeFieldInfoPtr_Users = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "Users");
			Function.NativeFieldInfoPtr_Predictors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "Predictors");
			Function.NativeFieldInfoPtr_EnvironmentVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "EnvironmentVariables");
			Function.NativeFieldInfoPtr_Predictions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "Predictions");
			Function.NativeFieldInfoPtr_Storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "Storage");
			Function.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "client");
			Function.NativeFieldInfoPtr_field_Internal_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "URL");
			Function.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100663302);
			Function.NativeMethodInfoPtr__ctor_Public_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100663303);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000025B8 File Offset: 0x000007B8
		public Function(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000025C4 File Offset: 0x000007C4
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000025F8 File Offset: 0x000007F8
		public unsafe UserService Users
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Users);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UserService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Users), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002620 File Offset: 0x00000820
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002654 File Offset: 0x00000854
		public unsafe PredictorService Predictors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Predictors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Predictors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000267C File Offset: 0x0000087C
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000026B0 File Offset: 0x000008B0
		public unsafe EnvironmentVariableService EnvironmentVariables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_EnvironmentVariables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvironmentVariableService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_EnvironmentVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000026D8 File Offset: 0x000008D8
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000270C File Offset: 0x0000090C
		public unsafe PredictionService Predictions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Predictions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Predictions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002734 File Offset: 0x00000934
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002768 File Offset: 0x00000968
		public unsafe StorageService Storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_Storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002790 File Offset: 0x00000990
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000027C4 File Offset: 0x000009C4
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000027EC File Offset: 0x000009EC
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000280C File Offset: 0x00000A0C
		public unsafe static string field_Internal_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Function.NativeFieldInfoPtr_field_Internal_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Function.NativeFieldInfoPtr_field_Internal_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_Users;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_Predictors;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_EnvironmentVariables;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_Predictions;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_Storage;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_field_Internal_Static_String_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IGraphClient_0;
	}
}
