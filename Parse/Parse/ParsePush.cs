using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;
using Parse.Push.Internal;

namespace Parse
{
	// Token: 0x02000072 RID: 114
	public class ParsePush : Object
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x00017064 File Offset: 0x00015264
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1013815, RefRangeEnd = 1013823, XrefRangeStart = 1013793, XrefRangeEnd = 1013815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePush()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x000170B0 File Offset: 0x000152B0
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00017108 File Offset: 0x00015308
		public unsafe ParseQuery<ParseInstallation> Query
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013823, XrefRangeEnd = 1013827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_Query_Public_get_ParseQuery_1_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseInstallation>>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1013840, RefRangeEnd = 1013842, XrefRangeStart = 1013827, XrefRangeEnd = 1013840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_Query_Public_set_Void_ParseQuery_1_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00017164 File Offset: 0x00015364
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x000171BC File Offset: 0x000153BC
		public unsafe IEnumerable<string> Channels
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013842, XrefRangeEnd = 1013846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_Channels_Public_get_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1013859, RefRangeEnd = 1013863, XrefRangeStart = 1013846, XrefRangeEnd = 1013859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_Channels_Public_set_Void_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00017218 File Offset: 0x00015418
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00017264 File Offset: 0x00015464
		public unsafe Nullable<DateTime> Expiration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013863, XrefRangeEnd = 1013866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_Expiration_Public_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013866, XrefRangeEnd = 1013878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_Expiration_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000172C4 File Offset: 0x000154C4
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00017310 File Offset: 0x00015510
		public unsafe Nullable<DateTime> PushTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013878, XrefRangeEnd = 1013881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_PushTime_Public_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013881, XrefRangeEnd = 1013893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_PushTime_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00017370 File Offset: 0x00015570
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x000173BC File Offset: 0x000155BC
		public unsafe Nullable<TimeSpan> ExpirationInterval
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013893, XrefRangeEnd = 1013896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_ExpirationInterval_Public_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013896, XrefRangeEnd = 1013908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_ExpirationInterval_Public_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001741C File Offset: 0x0001561C
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00017474 File Offset: 0x00015674
		public unsafe IDictionary<string, Object> Data
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013908, XrefRangeEnd = 1013912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_Data_Public_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1013925, RefRangeEnd = 1013929, XrefRangeStart = 1013912, XrefRangeEnd = 1013925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_Data_Public_set_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x000174D0 File Offset: 0x000156D0
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0001751C File Offset: 0x0001571C
		public unsafe string Alert
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013929, XrefRangeEnd = 1013933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_Alert_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1013946, RefRangeEnd = 1013950, XrefRangeStart = 1013933, XrefRangeEnd = 1013946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_set_Alert_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00017578 File Offset: 0x00015778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013950, XrefRangeEnd = 1013959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_Encode_Internal_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000175D0 File Offset: 0x000157D0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1013968, RefRangeEnd = 1013975, XrefRangeStart = 1013959, XrefRangeEnd = 1013968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MutateState(Action<MutablePushState> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_MutateState_Private_Void_Action_1_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0001762C File Offset: 0x0001582C
		public unsafe static IParsePushController PushController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013975, XrefRangeEnd = 1013983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_PushController_Private_Static_get_IParsePushController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushController>(intPtr3) : null;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00017674 File Offset: 0x00015874
		public unsafe static IParsePushChannelsController PushChannelsController
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1013991, RefRangeEnd = 1013993, XrefRangeStart = 1013983, XrefRangeEnd = 1013991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_get_PushChannelsController_Private_Static_get_IParsePushChannelsController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushChannelsController>(intPtr3) : null;
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000176BC File Offset: 0x000158BC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1014010, RefRangeEnd = 1014018, XrefRangeStart = 1013993, XrefRangeEnd = 1014010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SendAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00017714 File Offset: 0x00015914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014018, XrefRangeEnd = 1014031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SendAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendAsync_Public_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00017788 File Offset: 0x00015988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014031, XrefRangeEnd = 1014038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendAlertAsync(string alert)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(alert);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000177E8 File Offset: 0x000159E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014038, XrefRangeEnd = 1014055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendAlertAsync(string alert, string channel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(alert);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(channel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00017860 File Offset: 0x00015A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014055, XrefRangeEnd = 1014063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendAlertAsync(string alert, IEnumerable<string> channels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(alert);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(channels);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000178D8 File Offset: 0x00015AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014063, XrefRangeEnd = 1014071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendAlertAsync(string alert, ParseQuery<ParseInstallation> query)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(alert);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(query);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_ParseQuery_1_ParseInstallation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00017950 File Offset: 0x00015B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014071, XrefRangeEnd = 1014078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendDataAsync(IDictionary<string, Object> data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000179B0 File Offset: 0x00015BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014078, XrefRangeEnd = 1014095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendDataAsync(IDictionary<string, Object> data, string channel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(channel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00017A28 File Offset: 0x00015C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014095, XrefRangeEnd = 1014103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendDataAsync(IDictionary<string, Object> data, IEnumerable<string> channels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(channels);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00017AA0 File Offset: 0x00015CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014103, XrefRangeEnd = 1014111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SendDataAsync(IDictionary<string, Object> data, ParseQuery<ParseInstallation> query)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(query);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_ParseQuery_1_ParseInstallation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00017B18 File Offset: 0x00015D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014111, XrefRangeEnd = 1014119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_ParsePushNotificationReceived(EventHandler<ParsePushNotificationEventArgs> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_add_ParsePushNotificationReceived_Public_Static_add_Void_EventHandler_1_ParsePushNotificationEventArgs_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00017B64 File Offset: 0x00015D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014119, XrefRangeEnd = 1014127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_ParsePushNotificationReceived(EventHandler<ParsePushNotificationEventArgs> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_remove_ParsePushNotificationReceived_Public_Static_rem_Void_EventHandler_1_ParsePushNotificationEventArgs_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00017BB0 File Offset: 0x00015DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014127, XrefRangeEnd = 1014145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SubscribeAsync(string channel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(channel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00017C10 File Offset: 0x00015E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014145, XrefRangeEnd = 1014159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SubscribeAsync(string channel, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(channel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00017C8C File Offset: 0x00015E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014159, XrefRangeEnd = 1014167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SubscribeAsync(IEnumerable<string> channels)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00017CEC File Offset: 0x00015EEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1014174, RefRangeEnd = 1014177, XrefRangeStart = 1014167, XrefRangeEnd = 1014174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SubscribeAsync(IEnumerable<string> channels, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_IEnumerable_1_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00017D68 File Offset: 0x00015F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014177, XrefRangeEnd = 1014195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task UnsubscribeAsync(string channel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(channel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00017DC8 File Offset: 0x00015FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014195, XrefRangeEnd = 1014209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task UnsubscribeAsync(string channel, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(channel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00017E44 File Offset: 0x00016044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014209, XrefRangeEnd = 1014217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task UnsubscribeAsync(IEnumerable<string> channels)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00017EA4 File Offset: 0x000160A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1014224, RefRangeEnd = 1014227, XrefRangeStart = 1014217, XrefRangeEnd = 1014224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task UnsubscribeAsync(IEnumerable<string> channels, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_IEnumerable_1_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00017F20 File Offset: 0x00016120
		// Note: this type is marked as 'beforefieldinit'.
		static ParsePush()
		{
			Il2CppClassPointerStore<ParsePush>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParsePush");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush>.NativeClassPtr);
			ParsePush.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "mutex");
			ParsePush.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "state");
			ParsePush.NativeFieldInfoPtr_parsePushNotificationReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "parsePushNotificationReceived");
			ParsePush.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663783);
			ParsePush.NativeMethodInfoPtr_get_Query_Public_get_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663784);
			ParsePush.NativeMethodInfoPtr_set_Query_Public_set_Void_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663785);
			ParsePush.NativeMethodInfoPtr_get_Channels_Public_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663786);
			ParsePush.NativeMethodInfoPtr_set_Channels_Public_set_Void_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663787);
			ParsePush.NativeMethodInfoPtr_get_Expiration_Public_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663788);
			ParsePush.NativeMethodInfoPtr_set_Expiration_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663789);
			ParsePush.NativeMethodInfoPtr_get_PushTime_Public_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663790);
			ParsePush.NativeMethodInfoPtr_set_PushTime_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663791);
			ParsePush.NativeMethodInfoPtr_get_ExpirationInterval_Public_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663792);
			ParsePush.NativeMethodInfoPtr_set_ExpirationInterval_Public_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663793);
			ParsePush.NativeMethodInfoPtr_get_Data_Public_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663794);
			ParsePush.NativeMethodInfoPtr_set_Data_Public_set_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663795);
			ParsePush.NativeMethodInfoPtr_get_Alert_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663796);
			ParsePush.NativeMethodInfoPtr_set_Alert_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663797);
			ParsePush.NativeMethodInfoPtr_Encode_Internal_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663798);
			ParsePush.NativeMethodInfoPtr_MutateState_Private_Void_Action_1_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663799);
			ParsePush.NativeMethodInfoPtr_get_PushController_Private_Static_get_IParsePushController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663800);
			ParsePush.NativeMethodInfoPtr_get_PushChannelsController_Private_Static_get_IParsePushChannelsController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663801);
			ParsePush.NativeMethodInfoPtr_SendAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663802);
			ParsePush.NativeMethodInfoPtr_SendAsync_Public_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663803);
			ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663804);
			ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663805);
			ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663806);
			ParsePush.NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663807);
			ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663808);
			ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663809);
			ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663810);
			ParsePush.NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663811);
			ParsePush.NativeMethodInfoPtr_add_ParsePushNotificationReceived_Public_Static_add_Void_EventHandler_1_ParsePushNotificationEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663812);
			ParsePush.NativeMethodInfoPtr_remove_ParsePushNotificationReceived_Public_Static_rem_Void_EventHandler_1_ParsePushNotificationEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663813);
			ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663814);
			ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663815);
			ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663816);
			ParsePush.NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_IEnumerable_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663817);
			ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663818);
			ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663819);
			ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663820);
			ParsePush.NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_IEnumerable_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, 100663821);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00002409 File Offset: 0x00000609
		public ParsePush(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00018298 File Offset: 0x00016498
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000182CC File Offset: 0x000164CC
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000182F4 File Offset: 0x000164F4
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00018328 File Offset: 0x00016528
		public unsafe IPushState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPushState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00018350 File Offset: 0x00016550
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0001837B File Offset: 0x0001657B
		public unsafe static SynchronizedEventHandler<ParsePushNotificationEventArgs> parsePushNotificationReceived
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParsePush.NativeFieldInfoPtr_parsePushNotificationReceived, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizedEventHandler<ParsePushNotificationEventArgs>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParsePush.NativeFieldInfoPtr_parsePushNotificationReceived, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeFieldInfoPtr_parsePushNotificationReceived;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_get_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_set_Query_Public_set_Void_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_get_Channels_Public_get_IEnumerable_1_String_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_set_Channels_Public_set_Void_IEnumerable_1_String_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_get_Expiration_Public_get_Nullable_1_DateTime_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_set_Expiration_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_get_PushTime_Public_get_Nullable_1_DateTime_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_set_PushTime_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpirationInterval_Public_get_Nullable_1_TimeSpan_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_set_ExpirationInterval_Public_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_get_IDictionary_2_String_Object_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_set_Data_Public_set_Void_IDictionary_2_String_Object_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_get_Alert_Public_get_String_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_set_Alert_Public_set_Void_String_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Internal_IDictionary_2_String_Object_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_MutateState_Private_Void_Action_1_MutablePushState_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_get_PushController_Private_Static_get_IParsePushController_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_get_PushChannelsController_Private_Static_get_IParsePushChannelsController_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Task_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Task_CancellationToken_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_String_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_IEnumerable_1_String_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_SendAlertAsync_Public_Static_Task_String_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_String_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_IEnumerable_1_String_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_SendDataAsync_Public_Static_Task_IDictionary_2_String_Object_ParseQuery_1_ParseInstallation_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_add_ParsePushNotificationReceived_Public_Static_add_Void_EventHandler_1_ParsePushNotificationEventArgs_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_remove_ParsePushNotificationReceived_Public_Static_rem_Void_EventHandler_1_ParsePushNotificationEventArgs_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_String_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_String_CancellationToken_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_IEnumerable_1_String_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeAsync_Public_Static_Task_IEnumerable_1_String_CancellationToken_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_String_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_String_CancellationToken_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_IEnumerable_1_String_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeAsync_Public_Static_Task_IEnumerable_1_String_CancellationToken_0;

		// Token: 0x02000073 RID: 115
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique : Object
		{
			// Token: 0x06000449 RID: 1097 RVA: 0x00018390 File Offset: 0x00016590
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600044A RID: 1098 RVA: 0x000183DC File Offset: 0x000165DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013730, XrefRangeEnd = 1013744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_Query_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeMethodInfoPtr__set_Query_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600044B RID: 1099 RVA: 0x00018438 File Offset: 0x00016638
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique>.NativeClassPtr, 100663823);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeMethodInfoPtr__set_Query_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique>.NativeClassPtr, 100663824);
			}

			// Token: 0x0600044C RID: 1100 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x0600044D RID: 1101 RVA: 0x000184A0 File Offset: 0x000166A0
			// (set) Token: 0x0600044E RID: 1102 RVA: 0x000184D4 File Offset: 0x000166D4
			public unsafe ParseQuery<ParseInstallation> value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseInstallation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedPa1vaPaUnique.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000325 RID: 805
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000326 RID: 806
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000327 RID: 807
			private static readonly IntPtr NativeMethodInfoPtr__set_Query_b__0_Internal_Void_MutablePushState_0;
		}

		// Token: 0x02000074 RID: 116
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique : Object
		{
			// Token: 0x0600044F RID: 1103 RVA: 0x000184FC File Offset: 0x000166FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000450 RID: 1104 RVA: 0x00018548 File Offset: 0x00016748
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013744, XrefRangeEnd = 1013758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_Channels_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeMethodInfoPtr__set_Channels_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000451 RID: 1105 RVA: 0x000185A4 File Offset: 0x000167A4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique>.NativeClassPtr, 100663825);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeMethodInfoPtr__set_Channels_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique>.NativeClassPtr, 100663826);
			}

			// Token: 0x06000452 RID: 1106 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x06000453 RID: 1107 RVA: 0x0001860C File Offset: 0x0001680C
			// (set) Token: 0x06000454 RID: 1108 RVA: 0x00018640 File Offset: 0x00016840
			public unsafe IEnumerable<string> value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedIE1StvaUnique.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000328 RID: 808
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000329 RID: 809
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400032A RID: 810
			private static readonly IntPtr NativeMethodInfoPtr__set_Channels_b__0_Internal_Void_MutablePushState_0;
		}

		// Token: 0x02000075 RID: 117
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0 : Object
		{
			// Token: 0x06000455 RID: 1109 RVA: 0x00018668 File Offset: 0x00016868
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000456 RID: 1110 RVA: 0x000186B4 File Offset: 0x000168B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013758, XrefRangeEnd = 1013759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_Expiration_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeMethodInfoPtr__set_Expiration_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000457 RID: 1111 RVA: 0x00018710 File Offset: 0x00016910
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0>.NativeClassPtr, 100663827);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeMethodInfoPtr__set_Expiration_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0>.NativeClassPtr, 100663828);
			}

			// Token: 0x06000458 RID: 1112 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000459 RID: 1113 RVA: 0x00018778 File Offset: 0x00016978
			// (set) Token: 0x0600045A RID: 1114 RVA: 0x000187AA File Offset: 0x000169AA
			public Nullable<DateTime> value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeFieldInfoPtr_value);
					return new Nullable<DateTime>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu0.NativeFieldInfoPtr_value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400032B RID: 811
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400032C RID: 812
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400032D RID: 813
			private static readonly IntPtr NativeMethodInfoPtr__set_Expiration_b__0_Internal_Void_MutablePushState_0;
		}

		// Token: 0x02000076 RID: 118
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass14_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1 : Object
		{
			// Token: 0x0600045B RID: 1115 RVA: 0x000187E0 File Offset: 0x000169E0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x0001882C File Offset: 0x00016A2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013759, XrefRangeEnd = 1013774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_PushTime_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeMethodInfoPtr__set_PushTime_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600045D RID: 1117 RVA: 0x00018888 File Offset: 0x00016A88
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass14_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1>.NativeClassPtr, 100663829);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeMethodInfoPtr__set_PushTime_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1>.NativeClassPtr, 100663830);
			}

			// Token: 0x0600045E RID: 1118 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600045F RID: 1119 RVA: 0x000188F0 File Offset: 0x00016AF0
			// (set) Token: 0x06000460 RID: 1120 RVA: 0x00018922 File Offset: 0x00016B22
			public Nullable<DateTime> value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeFieldInfoPtr_value);
					return new Nullable<DateTime>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1DavaVosVoMu1.NativeFieldInfoPtr_value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400032E RID: 814
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400032F RID: 815
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000330 RID: 816
			private static readonly IntPtr NativeMethodInfoPtr__set_PushTime_b__0_Internal_Void_MutablePushState_0;
		}

		// Token: 0x02000077 RID: 119
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass17_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique : Object
		{
			// Token: 0x06000461 RID: 1121 RVA: 0x00018958 File Offset: 0x00016B58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000462 RID: 1122 RVA: 0x000189A4 File Offset: 0x00016BA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013774, XrefRangeEnd = 1013775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_ExpirationInterval_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeMethodInfoPtr__set_ExpirationInterval_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000463 RID: 1123 RVA: 0x00018A00 File Offset: 0x00016C00
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique>.NativeClassPtr, 100663831);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeMethodInfoPtr__set_ExpirationInterval_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique>.NativeClassPtr, 100663832);
			}

			// Token: 0x06000464 RID: 1124 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000465 RID: 1125 RVA: 0x00018A68 File Offset: 0x00016C68
			// (set) Token: 0x06000466 RID: 1126 RVA: 0x00018A9A File Offset: 0x00016C9A
			public Nullable<TimeSpan> value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeFieldInfoPtr_value);
					return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedNu1TivaUnique.NativeFieldInfoPtr_value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000331 RID: 817
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000332 RID: 818
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000333 RID: 819
			private static readonly IntPtr NativeMethodInfoPtr__set_ExpirationInterval_b__0_Internal_Void_MutablePushState_0;
		}

		// Token: 0x02000078 RID: 120
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass20_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique : Object
		{
			// Token: 0x06000467 RID: 1127 RVA: 0x00018AD0 File Offset: 0x00016CD0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000468 RID: 1128 RVA: 0x00018B1C File Offset: 0x00016D1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013775, XrefRangeEnd = 1013784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_Data_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeMethodInfoPtr__set_Data_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000469 RID: 1129 RVA: 0x00018B78 File Offset: 0x00016D78
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass20_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique>.NativeClassPtr, 100663833);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeMethodInfoPtr__set_Data_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique>.NativeClassPtr, 100663834);
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x0600046B RID: 1131 RVA: 0x00018BE0 File Offset: 0x00016DE0
			// (set) Token: 0x0600046C RID: 1132 RVA: 0x00018C14 File Offset: 0x00016E14
			public unsafe IDictionary<string, Object> value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedID2StObvaUnique.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000334 RID: 820
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000335 RID: 821
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000336 RID: 822
			private static readonly IntPtr NativeMethodInfoPtr__set_Data_b__0_Internal_Void_MutablePushState_0;
		}

		// Token: 0x02000079 RID: 121
		[ObfuscatedName("Parse.ParsePush/<>c__DisplayClass23_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStvaUnique : Object
		{
			// Token: 0x0600046D RID: 1133 RVA: 0x00018C3C File Offset: 0x00016E3C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStvaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600046E RID: 1134 RVA: 0x00018C88 File Offset: 0x00016E88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013784, XrefRangeEnd = 1013793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _set_Alert_b__0(MutablePushState s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeMethodInfoPtr__set_Alert_b__0_Internal_Void_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600046F RID: 1135 RVA: 0x00018CE4 File Offset: 0x00016EE4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStvaUnique()
			{
				Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePush>.NativeClassPtr, "<>c__DisplayClass23_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique>.NativeClassPtr);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique>.NativeClassPtr, "value");
				ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique>.NativeClassPtr, 100663835);
				ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeMethodInfoPtr__set_Alert_b__0_Internal_Void_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique>.NativeClassPtr, 100663836);
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStvaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000471 RID: 1137 RVA: 0x00018D4C File Offset: 0x00016F4C
			// (set) Token: 0x06000472 RID: 1138 RVA: 0x00018D75 File Offset: 0x00016F75
			public unsafe string value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeFieldInfoPtr_value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePush.ObjectCompilerGeneratedNPrivateSealedStvaUnique.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000337 RID: 823
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000338 RID: 824
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000339 RID: 825
			private static readonly IntPtr NativeMethodInfoPtr__set_Alert_b__0_Internal_Void_MutablePushState_0;
		}
	}
}
