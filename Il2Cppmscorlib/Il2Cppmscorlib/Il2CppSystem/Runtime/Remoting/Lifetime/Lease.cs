using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Lifetime
{
	// Token: 0x02000447 RID: 1095
	public class Lease : MarshalByRefObject
	{
		// Token: 0x0600358F RID: 13711 RVA: 0x0012BA84 File Offset: 0x00129C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321958, XrefRangeEnd = 1321979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lease()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lease>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06003590 RID: 13712 RVA: 0x0012BAD0 File Offset: 0x00129CD0
		public unsafe virtual TimeSpan CurrentLeaseTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321979, XrefRangeEnd = 1321984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_get_CurrentLeaseTime_Public_Virtual_Final_New_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06003591 RID: 13713 RVA: 0x0012BB20 File Offset: 0x00129D20
		public unsafe virtual LeaseState CurrentState
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_get_CurrentState_Public_Virtual_Final_New_get_LeaseState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x0012BB70 File Offset: 0x00129D70
		[CallerCount(0)]
		public unsafe void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_Activate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06003593 RID: 13715 RVA: 0x0012BBB4 File Offset: 0x00129DB4
		public unsafe virtual TimeSpan RenewOnCallTime
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_get_RenewOnCallTime_Public_Virtual_Final_New_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x0012BC04 File Offset: 0x00129E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321984, XrefRangeEnd = 1321995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TimeSpan Renew(TimeSpan renewalTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renewalTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_Renew_Public_Virtual_Final_New_TimeSpan_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x0012BC68 File Offset: 0x00129E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322004, RefRangeEnd = 1322005, XrefRangeStart = 1321995, XrefRangeEnd = 1322004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unregister(ISponsor obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_Unregister_Public_Virtual_Final_New_Void_ISponsor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x0012BCC4 File Offset: 0x00129EC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322016, RefRangeEnd = 1322017, XrefRangeStart = 1322005, XrefRangeEnd = 1322016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_UpdateState_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x0012BD08 File Offset: 0x00129F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322017, XrefRangeEnd = 1322051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNextSponsor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_CheckNextSponsor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x0012BD4C File Offset: 0x00129F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322051, XrefRangeEnd = 1322115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessSponsorResponse(Object state, bool timedOut)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timedOut;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.NativeMethodInfoPtr_ProcessSponsorResponse_Private_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x0012BDB8 File Offset: 0x00129FB8
		// Note: this type is marked as 'beforefieldinit'.
		static Lease()
		{
			Il2CppClassPointerStore<Lease>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Lifetime", "Lease");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lease>.NativeClassPtr);
			Lease.NativeFieldInfoPtr__leaseExpireTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_leaseExpireTime");
			Lease.NativeFieldInfoPtr__currentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_currentState");
			Lease.NativeFieldInfoPtr__initialLeaseTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_initialLeaseTime");
			Lease.NativeFieldInfoPtr__renewOnCallTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_renewOnCallTime");
			Lease.NativeFieldInfoPtr__sponsorshipTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_sponsorshipTimeout");
			Lease.NativeFieldInfoPtr__sponsors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_sponsors");
			Lease.NativeFieldInfoPtr__renewingSponsors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_renewingSponsors");
			Lease.NativeFieldInfoPtr__renewalDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lease>.NativeClassPtr, "_renewalDelegate");
			Lease.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670821);
			Lease.NativeMethodInfoPtr_get_CurrentLeaseTime_Public_Virtual_Final_New_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670822);
			Lease.NativeMethodInfoPtr_get_CurrentState_Public_Virtual_Final_New_get_LeaseState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670823);
			Lease.NativeMethodInfoPtr_Activate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670824);
			Lease.NativeMethodInfoPtr_get_RenewOnCallTime_Public_Virtual_Final_New_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670825);
			Lease.NativeMethodInfoPtr_Renew_Public_Virtual_Final_New_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670826);
			Lease.NativeMethodInfoPtr_Unregister_Public_Virtual_Final_New_Void_ISponsor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670827);
			Lease.NativeMethodInfoPtr_UpdateState_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670828);
			Lease.NativeMethodInfoPtr_CheckNextSponsor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670829);
			Lease.NativeMethodInfoPtr_ProcessSponsorResponse_Private_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease>.NativeClassPtr, 100670830);
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public Lease(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600359B RID: 13723 RVA: 0x0012BF50 File Offset: 0x0012A150
		// (set) Token: 0x0600359C RID: 13724 RVA: 0x0012BF78 File Offset: 0x0012A178
		public unsafe DateTime _leaseExpireTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__leaseExpireTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__leaseExpireTime)) = value;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600359D RID: 13725 RVA: 0x0012BF9C File Offset: 0x0012A19C
		// (set) Token: 0x0600359E RID: 13726 RVA: 0x0012BFC4 File Offset: 0x0012A1C4
		public unsafe LeaseState _currentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__currentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__currentState)) = value;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x0600359F RID: 13727 RVA: 0x0012BFE8 File Offset: 0x0012A1E8
		// (set) Token: 0x060035A0 RID: 13728 RVA: 0x0012C010 File Offset: 0x0012A210
		public unsafe TimeSpan _initialLeaseTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__initialLeaseTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__initialLeaseTime)) = value;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060035A1 RID: 13729 RVA: 0x0012C034 File Offset: 0x0012A234
		// (set) Token: 0x060035A2 RID: 13730 RVA: 0x0012C05C File Offset: 0x0012A25C
		public unsafe TimeSpan _renewOnCallTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__renewOnCallTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__renewOnCallTime)) = value;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060035A3 RID: 13731 RVA: 0x0012C080 File Offset: 0x0012A280
		// (set) Token: 0x060035A4 RID: 13732 RVA: 0x0012C0A8 File Offset: 0x0012A2A8
		public unsafe TimeSpan _sponsorshipTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__sponsorshipTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__sponsorshipTimeout)) = value;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x0012C0CC File Offset: 0x0012A2CC
		// (set) Token: 0x060035A6 RID: 13734 RVA: 0x0012C100 File Offset: 0x0012A300
		public unsafe ArrayList _sponsors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__sponsors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__sponsors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060035A7 RID: 13735 RVA: 0x0012C128 File Offset: 0x0012A328
		// (set) Token: 0x060035A8 RID: 13736 RVA: 0x0012C15C File Offset: 0x0012A35C
		public unsafe Queue _renewingSponsors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__renewingSponsors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__renewingSponsors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060035A9 RID: 13737 RVA: 0x0012C184 File Offset: 0x0012A384
		// (set) Token: 0x060035AA RID: 13738 RVA: 0x0012C1B8 File Offset: 0x0012A3B8
		public unsafe Lease.RenewalDelegate _renewalDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__renewalDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lease.RenewalDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lease.NativeFieldInfoPtr__renewalDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002EA0 RID: 11936
		private static readonly IntPtr NativeFieldInfoPtr__leaseExpireTime;

		// Token: 0x04002EA1 RID: 11937
		private static readonly IntPtr NativeFieldInfoPtr__currentState;

		// Token: 0x04002EA2 RID: 11938
		private static readonly IntPtr NativeFieldInfoPtr__initialLeaseTime;

		// Token: 0x04002EA3 RID: 11939
		private static readonly IntPtr NativeFieldInfoPtr__renewOnCallTime;

		// Token: 0x04002EA4 RID: 11940
		private static readonly IntPtr NativeFieldInfoPtr__sponsorshipTimeout;

		// Token: 0x04002EA5 RID: 11941
		private static readonly IntPtr NativeFieldInfoPtr__sponsors;

		// Token: 0x04002EA6 RID: 11942
		private static readonly IntPtr NativeFieldInfoPtr__renewingSponsors;

		// Token: 0x04002EA7 RID: 11943
		private static readonly IntPtr NativeFieldInfoPtr__renewalDelegate;

		// Token: 0x04002EA8 RID: 11944
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002EA9 RID: 11945
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentLeaseTime_Public_Virtual_Final_New_get_TimeSpan_0;

		// Token: 0x04002EAA RID: 11946
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentState_Public_Virtual_Final_New_get_LeaseState_0;

		// Token: 0x04002EAB RID: 11947
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Void_0;

		// Token: 0x04002EAC RID: 11948
		private static readonly IntPtr NativeMethodInfoPtr_get_RenewOnCallTime_Public_Virtual_Final_New_get_TimeSpan_0;

		// Token: 0x04002EAD RID: 11949
		private static readonly IntPtr NativeMethodInfoPtr_Renew_Public_Virtual_Final_New_TimeSpan_TimeSpan_0;

		// Token: 0x04002EAE RID: 11950
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Virtual_Final_New_Void_ISponsor_0;

		// Token: 0x04002EAF RID: 11951
		private static readonly IntPtr NativeMethodInfoPtr_UpdateState_Internal_Void_0;

		// Token: 0x04002EB0 RID: 11952
		private static readonly IntPtr NativeMethodInfoPtr_CheckNextSponsor_Private_Void_0;

		// Token: 0x04002EB1 RID: 11953
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSponsorResponse_Private_Void_Object_Boolean_0;

		// Token: 0x02000448 RID: 1096
		public sealed class RenewalDelegate : MulticastDelegate
		{
			// Token: 0x060035AB RID: 13739 RVA: 0x0012C1E0 File Offset: 0x0012A3E0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 890079, RefRangeEnd = 890080, XrefRangeStart = 890079, XrefRangeEnd = 890080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenewalDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lease.RenewalDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.RenewalDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060035AC RID: 13740 RVA: 0x0012C258 File Offset: 0x0012A458
			[CallerCount(0)]
			public unsafe TimeSpan Invoke(ILease lease)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(lease);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.RenewalDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TimeSpan_ILease_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060035AD RID: 13741 RVA: 0x0012C2C0 File Offset: 0x0012A4C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ILease lease, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(lease);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.RenewalDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ILease_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060035AE RID: 13742 RVA: 0x0012C360 File Offset: 0x0012A560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimeSpan EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lease.RenewalDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_TimeSpan_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060035AF RID: 13743 RVA: 0x0012C3C8 File Offset: 0x0012A5C8
			// Note: this type is marked as 'beforefieldinit'.
			static RenewalDelegate()
			{
				Il2CppClassPointerStore<Lease.RenewalDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Lease>.NativeClassPtr, "RenewalDelegate");
				Lease.RenewalDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease.RenewalDelegate>.NativeClassPtr, 100670831);
				Lease.RenewalDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TimeSpan_ILease_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease.RenewalDelegate>.NativeClassPtr, 100670832);
				Lease.RenewalDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ILease_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease.RenewalDelegate>.NativeClassPtr, 100670833);
				Lease.RenewalDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_TimeSpan_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lease.RenewalDelegate>.NativeClassPtr, 100670834);
			}

			// Token: 0x060035B0 RID: 13744 RVA: 0x00005EF1 File Offset: 0x000040F1
			public RenewalDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060035B1 RID: 13745 RVA: 0x0012C439 File Offset: 0x0012A639
			public static implicit operator Lease.RenewalDelegate(Func<ILease, TimeSpan> A_0)
			{
				return DelegateSupport.ConvertDelegate<Lease.RenewalDelegate>(A_0);
			}

			// Token: 0x060035B2 RID: 13746 RVA: 0x0012C441 File Offset: 0x0012A641
			public static Lease.RenewalDelegate operator +(Lease.RenewalDelegate A_0, Lease.RenewalDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Lease.RenewalDelegate>();
			}

			// Token: 0x060035B3 RID: 13747 RVA: 0x0012C44F File Offset: 0x0012A64F
			public static Lease.RenewalDelegate operator -(Lease.RenewalDelegate A_0, Lease.RenewalDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Lease.RenewalDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04002EB2 RID: 11954
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04002EB3 RID: 11955
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TimeSpan_ILease_0;

			// Token: 0x04002EB4 RID: 11956
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ILease_AsyncCallback_Object_0;

			// Token: 0x04002EB5 RID: 11957
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_TimeSpan_IAsyncResult_0;
		}
	}
}
