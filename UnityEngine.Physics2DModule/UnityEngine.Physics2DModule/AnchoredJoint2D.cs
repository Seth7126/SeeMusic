using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000121 RID: 289
	public class AnchoredJoint2D : Joint2D
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000B9C8 File Offset: 0x00009BC8
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0000BBDD File Offset: 0x00009DDD
		public unsafe Vector2 anchor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1177858, RefRangeEnd = 1177860, XrefRangeStart = 1177856, XrefRangeEnd = 1177858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnchoredJoint2D.NativeMethodInfoPtr_get_anchor_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_anchor_Injected(ref value);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0000BA18 File Offset: 0x00009C18
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0000BBE7 File Offset: 0x00009DE7
		public unsafe Vector2 connectedAnchor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1177862, RefRangeEnd = 1177864, XrefRangeStart = 1177860, XrefRangeEnd = 1177862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnchoredJoint2D.NativeMethodInfoPtr_get_connectedAnchor_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_connectedAnchor_Injected(ref value);
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0000BA68 File Offset: 0x00009C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177864, XrefRangeEnd = 1177866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_anchor_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnchoredJoint2D.NativeMethodInfoPtr_get_anchor_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0000BAC0 File Offset: 0x00009CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177866, XrefRangeEnd = 1177868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_connectedAnchor_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnchoredJoint2D.NativeMethodInfoPtr_get_connectedAnchor_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0000BB18 File Offset: 0x00009D18
		// Note: this type is marked as 'beforefieldinit'.
		static AnchoredJoint2D()
		{
			Il2CppClassPointerStore<AnchoredJoint2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "AnchoredJoint2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnchoredJoint2D>.NativeClassPtr);
			AnchoredJoint2D.NativeMethodInfoPtr_get_anchor_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnchoredJoint2D>.NativeClassPtr, 100663359);
			AnchoredJoint2D.NativeMethodInfoPtr_get_connectedAnchor_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnchoredJoint2D>.NativeClassPtr, 100663360);
			AnchoredJoint2D.NativeMethodInfoPtr_get_anchor_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnchoredJoint2D>.NativeClassPtr, 100663361);
			AnchoredJoint2D.NativeMethodInfoPtr_get_connectedAnchor_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnchoredJoint2D>.NativeClassPtr, 100663362);
			AnchoredJoint2D.get_autoConfigureConnectedAnchorDelegateField = IL2CPP.ResolveICall<AnchoredJoint2D.get_autoConfigureConnectedAnchorDelegate>("UnityEngine.AnchoredJoint2D::get_autoConfigureConnectedAnchor");
			AnchoredJoint2D.set_autoConfigureConnectedAnchorDelegateField = IL2CPP.ResolveICall<AnchoredJoint2D.set_autoConfigureConnectedAnchorDelegate>("UnityEngine.AnchoredJoint2D::set_autoConfigureConnectedAnchor");
			AnchoredJoint2D.set_anchor_InjectedDelegateField = IL2CPP.ResolveICall<AnchoredJoint2D.set_anchor_InjectedDelegate>("UnityEngine.AnchoredJoint2D::set_anchor_Injected");
			AnchoredJoint2D.set_connectedAnchor_InjectedDelegateField = IL2CPP.ResolveICall<AnchoredJoint2D.set_connectedAnchor_InjectedDelegate>("UnityEngine.AnchoredJoint2D::set_connectedAnchor_Injected");
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0000BBD4 File Offset: 0x00009DD4
		public AnchoredJoint2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0000BBF1 File Offset: 0x00009DF1
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0000BC03 File Offset: 0x00009E03
		public bool autoConfigureConnectedAnchor
		{
			get
			{
				return AnchoredJoint2D.get_autoConfigureConnectedAnchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AnchoredJoint2D.set_autoConfigureConnectedAnchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0000BC19 File Offset: 0x00009E19
		public void set_anchor_Injected(ref Vector2 value)
		{
			AnchoredJoint2D.set_anchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0000BC2F File Offset: 0x00009E2F
		public void set_connectedAnchor_Injected(ref Vector2 value)
		{
			AnchoredJoint2D.set_connectedAnchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_get_anchor_Public_get_Vector2_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_get_connectedAnchor_Public_get_Vector2_0;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_get_anchor_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_get_connectedAnchor_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04000199 RID: 409
		private static readonly AnchoredJoint2D.get_autoConfigureConnectedAnchorDelegate get_autoConfigureConnectedAnchorDelegateField;

		// Token: 0x0400019A RID: 410
		private static readonly AnchoredJoint2D.set_autoConfigureConnectedAnchorDelegate set_autoConfigureConnectedAnchorDelegateField;

		// Token: 0x0400019B RID: 411
		private static readonly AnchoredJoint2D.set_anchor_InjectedDelegate set_anchor_InjectedDelegateField;

		// Token: 0x0400019C RID: 412
		private static readonly AnchoredJoint2D.set_connectedAnchor_InjectedDelegate set_connectedAnchor_InjectedDelegateField;

		// Token: 0x02000122 RID: 290
		// (Invoke) Token: 0x06000589 RID: 1417
		private delegate bool get_autoConfigureConnectedAnchorDelegate(IntPtr @this);

		// Token: 0x02000123 RID: 291
		// (Invoke) Token: 0x0600058B RID: 1419
		private delegate void set_autoConfigureConnectedAnchorDelegate(IntPtr @this, bool value);

		// Token: 0x02000124 RID: 292
		// (Invoke) Token: 0x0600058D RID: 1421
		private delegate void set_anchor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000125 RID: 293
		// (Invoke) Token: 0x0600058F RID: 1423
		private delegate void set_connectedAnchor_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
