using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000021 RID: 33
	public class BillingClientStateListener : AndroidJavaProxy
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00007204 File Offset: 0x00005404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062617, XrefRangeEnd = 1062623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BillingClientStateListener()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BillingClientStateListener.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007250 File Offset: 0x00005450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterOnConnected(Action onConnected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onConnected);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BillingClientStateListener.NativeMethodInfoPtr_RegisterOnConnected_Public_Virtual_Final_New_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000072AC File Offset: 0x000054AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterOnDisconnected(Action<GoogleBillingResponseCode> onDisconnected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onDisconnected);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BillingClientStateListener.NativeMethodInfoPtr_RegisterOnDisconnected_Public_Virtual_Final_New_Void_Action_1_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007308 File Offset: 0x00005508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062623, XrefRangeEnd = 1062633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onBillingSetupFinished(AndroidJavaObject billingResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BillingClientStateListener.NativeMethodInfoPtr_onBillingSetupFinished_Internal_Void_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00007364 File Offset: 0x00005564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062633, XrefRangeEnd = 1062634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onBillingServiceDisconnected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BillingClientStateListener.NativeMethodInfoPtr_onBillingServiceDisconnected_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000073A8 File Offset: 0x000055A8
		// Note: this type is marked as 'beforefieldinit'.
		static BillingClientStateListener()
		{
			Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "BillingClientStateListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr);
			BillingClientStateListener.NativeFieldInfoPtr_m_OnConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, "m_OnConnected");
			BillingClientStateListener.NativeFieldInfoPtr_m_Disconnect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, "m_Disconnect");
			BillingClientStateListener.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, 100663396);
			BillingClientStateListener.NativeMethodInfoPtr_RegisterOnConnected_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, 100663397);
			BillingClientStateListener.NativeMethodInfoPtr_RegisterOnDisconnected_Public_Virtual_Final_New_Void_Action_1_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, 100663398);
			BillingClientStateListener.NativeMethodInfoPtr_onBillingSetupFinished_Internal_Void_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, 100663399);
			BillingClientStateListener.NativeMethodInfoPtr_onBillingServiceDisconnected_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BillingClientStateListener>.NativeClassPtr, 100663400);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007464 File Offset: 0x00005664
		public BillingClientStateListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00007470 File Offset: 0x00005670
		// (set) Token: 0x06000139 RID: 313 RVA: 0x000074A4 File Offset: 0x000056A4
		public unsafe Action m_OnConnected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BillingClientStateListener.NativeFieldInfoPtr_m_OnConnected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BillingClientStateListener.NativeFieldInfoPtr_m_OnConnected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000074CC File Offset: 0x000056CC
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00007500 File Offset: 0x00005700
		public unsafe Action<GoogleBillingResponseCode> m_Disconnect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BillingClientStateListener.NativeFieldInfoPtr_m_Disconnect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GoogleBillingResponseCode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BillingClientStateListener.NativeFieldInfoPtr_m_Disconnect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_m_OnConnected;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_m_Disconnect;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOnConnected_Public_Virtual_Final_New_Void_Action_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOnDisconnected_Public_Virtual_Final_New_Void_Action_1_GoogleBillingResponseCode_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_onBillingSetupFinished_Internal_Void_AndroidJavaObject_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_onBillingServiceDisconnected_Internal_Void_0;
	}
}
