using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Push.Internal
{
	// Token: 0x020000CF RID: 207
	public class MutablePushState : Object
	{
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00028224 File Offset: 0x00026424
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0002827C File Offset: 0x0002647C
		public unsafe virtual ParseQuery<ParseInstallation> Query
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_Query_Public_Virtual_Final_New_get_ParseQuery_1_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseInstallation>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_Query_Public_set_Void_ParseQuery_1_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x000282D8 File Offset: 0x000264D8
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x00028330 File Offset: 0x00026530
		public unsafe virtual IEnumerable<string> Channels
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_Channels_Public_Virtual_Final_New_get_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_Channels_Public_set_Void_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0002838C File Offset: 0x0002658C
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x000283D8 File Offset: 0x000265D8
		public unsafe virtual Nullable<DateTime> Expiration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_Expiration_Public_Virtual_Final_New_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_Expiration_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00028438 File Offset: 0x00026638
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00028484 File Offset: 0x00026684
		public unsafe virtual Nullable<TimeSpan> ExpirationInterval
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_ExpirationInterval_Public_Virtual_Final_New_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_ExpirationInterval_Public_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000284E4 File Offset: 0x000266E4
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00028530 File Offset: 0x00026730
		public unsafe virtual Nullable<DateTime> PushTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_PushTime_Public_Virtual_Final_New_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_PushTime_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00028590 File Offset: 0x00026790
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x000285E8 File Offset: 0x000267E8
		public unsafe virtual IDictionary<string, Object> Data
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_Data_Public_Virtual_Final_New_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_Data_Public_set_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00028644 File Offset: 0x00026844
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x00028690 File Offset: 0x00026890
		public unsafe virtual string Alert
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_get_Alert_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_set_Alert_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000286EC File Offset: 0x000268EC
		[CallerCount(0)]
		public unsafe virtual IPushState MutatedClone(Action<MutablePushState> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr_MutatedClone_Public_Virtual_Final_New_IPushState_Action_1_MutablePushState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPushState>(intPtr3) : null;
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0002875C File Offset: 0x0002695C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019904, XrefRangeEnd = 1019925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual MutablePushState MutableClone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MutablePushState.NativeMethodInfoPtr_MutableClone_Protected_Virtual_New_MutablePushState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MutablePushState>(intPtr3) : null;
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000287C0 File Offset: 0x000269C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019925, XrefRangeEnd = 1019952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MutablePushState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00028834 File Offset: 0x00026A34
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MutablePushState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00028890 File Offset: 0x00026A90
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MutablePushState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutablePushState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000288DC File Offset: 0x00026ADC
		// Note: this type is marked as 'beforefieldinit'.
		static MutablePushState()
		{
			Il2CppClassPointerStore<MutablePushState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "MutablePushState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr);
			MutablePushState.NativeFieldInfoPtr_field_Private_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<Query>k__BackingField");
			MutablePushState.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<Channels>k__BackingField");
			MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<Expiration>k__BackingField");
			MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<ExpirationInterval>k__BackingField");
			MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<PushTime>k__BackingField");
			MutablePushState.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<Data>k__BackingField");
			MutablePushState.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, "<Alert>k__BackingField");
			MutablePushState.NativeMethodInfoPtr_get_Query_Public_Virtual_Final_New_get_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664208);
			MutablePushState.NativeMethodInfoPtr_set_Query_Public_set_Void_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664209);
			MutablePushState.NativeMethodInfoPtr_get_Channels_Public_Virtual_Final_New_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664210);
			MutablePushState.NativeMethodInfoPtr_set_Channels_Public_set_Void_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664211);
			MutablePushState.NativeMethodInfoPtr_get_Expiration_Public_Virtual_Final_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664212);
			MutablePushState.NativeMethodInfoPtr_set_Expiration_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664213);
			MutablePushState.NativeMethodInfoPtr_get_ExpirationInterval_Public_Virtual_Final_New_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664214);
			MutablePushState.NativeMethodInfoPtr_set_ExpirationInterval_Public_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664215);
			MutablePushState.NativeMethodInfoPtr_get_PushTime_Public_Virtual_Final_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664216);
			MutablePushState.NativeMethodInfoPtr_set_PushTime_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664217);
			MutablePushState.NativeMethodInfoPtr_get_Data_Public_Virtual_Final_New_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664218);
			MutablePushState.NativeMethodInfoPtr_set_Data_Public_set_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664219);
			MutablePushState.NativeMethodInfoPtr_get_Alert_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664220);
			MutablePushState.NativeMethodInfoPtr_set_Alert_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664221);
			MutablePushState.NativeMethodInfoPtr_MutatedClone_Public_Virtual_Final_New_IPushState_Action_1_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664222);
			MutablePushState.NativeMethodInfoPtr_MutableClone_Protected_Virtual_New_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664223);
			MutablePushState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664224);
			MutablePushState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664225);
			MutablePushState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutablePushState>.NativeClassPtr, 100664226);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00002409 File Offset: 0x00000609
		public MutablePushState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00028B14 File Offset: 0x00026D14
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x00028B48 File Offset: 0x00026D48
		public unsafe ParseQuery<ParseInstallation> field_Private_ParseQuery_1_ParseInstallation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_ParseQuery_1_ParseInstallation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseInstallation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_ParseQuery_1_ParseInstallation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00028B70 File Offset: 0x00026D70
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00028BA4 File Offset: 0x00026DA4
		public unsafe IEnumerable<string> field_Private_IEnumerable_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00028BCC File Offset: 0x00026DCC
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00028BFE File Offset: 0x00026DFE
		public Nullable<DateTime> field_Private_Nullable_1_DateTime_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0);
				return new Nullable<DateTime>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00028C34 File Offset: 0x00026E34
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00028C66 File Offset: 0x00026E66
		public Nullable<TimeSpan> field_Private_Nullable_1_TimeSpan_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0);
				return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00028C9C File Offset: 0x00026E9C
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00028CCE File Offset: 0x00026ECE
		public Nullable<DateTime> field_Private_Nullable_1_DateTime_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1);
				return new Nullable<DateTime>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00028D04 File Offset: 0x00026F04
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00028D38 File Offset: 0x00026F38
		public unsafe IDictionary<string, Object> field_Private_IDictionary_2_String_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00028D60 File Offset: 0x00026F60
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x00028D89 File Offset: 0x00026F89
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutablePushState.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ParseQuery_1_ParseInstallation_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_Virtual_Final_New_get_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_set_Query_Public_set_Void_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr_get_Channels_Public_Virtual_Final_New_get_IEnumerable_1_String_0;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeMethodInfoPtr_set_Channels_Public_set_Void_IEnumerable_1_String_0;

		// Token: 0x04000546 RID: 1350
		private static readonly IntPtr NativeMethodInfoPtr_get_Expiration_Public_Virtual_Final_New_get_Nullable_1_DateTime_0;

		// Token: 0x04000547 RID: 1351
		private static readonly IntPtr NativeMethodInfoPtr_set_Expiration_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x04000548 RID: 1352
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpirationInterval_Public_Virtual_Final_New_get_Nullable_1_TimeSpan_0;

		// Token: 0x04000549 RID: 1353
		private static readonly IntPtr NativeMethodInfoPtr_set_ExpirationInterval_Public_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x0400054A RID: 1354
		private static readonly IntPtr NativeMethodInfoPtr_get_PushTime_Public_Virtual_Final_New_get_Nullable_1_DateTime_0;

		// Token: 0x0400054B RID: 1355
		private static readonly IntPtr NativeMethodInfoPtr_set_PushTime_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x0400054C RID: 1356
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_Virtual_Final_New_get_IDictionary_2_String_Object_0;

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_set_Data_Public_set_Void_IDictionary_2_String_Object_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_get_Alert_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_set_Alert_Public_set_Void_String_0;

		// Token: 0x04000550 RID: 1360
		private static readonly IntPtr NativeMethodInfoPtr_MutatedClone_Public_Virtual_Final_New_IPushState_Action_1_MutablePushState_0;

		// Token: 0x04000551 RID: 1361
		private static readonly IntPtr NativeMethodInfoPtr_MutableClone_Protected_Virtual_New_MutablePushState_0;

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
