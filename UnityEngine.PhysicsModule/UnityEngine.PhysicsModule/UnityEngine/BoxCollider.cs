using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000B3 RID: 179
	public class BoxCollider : Collider
	{
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0000887C File Offset: 0x00006A7C
		// (set) Token: 0x0600037F RID: 895 RVA: 0x0000864C File Offset: 0x0000684C
		public unsafe Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1175725, RefRangeEnd = 1175729, XrefRangeStart = 1175723, XrefRangeEnd = 1175725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxCollider.NativeMethodInfoPtr_set_center_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00008894 File Offset: 0x00006A94
		// (set) Token: 0x06000380 RID: 896 RVA: 0x000086A0 File Offset: 0x000068A0
		public unsafe Vector3 size
		{
			get
			{
				Vector3 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1175731, RefRangeEnd = 1175737, XrefRangeStart = 1175729, XrefRangeEnd = 1175731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxCollider.NativeMethodInfoPtr_set_size_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000086F4 File Offset: 0x000068F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175737, XrefRangeEnd = 1175739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_center_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxCollider.NativeMethodInfoPtr_set_center_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000874C File Offset: 0x0000694C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175739, XrefRangeEnd = 1175741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_size_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxCollider.NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x000087A4 File Offset: 0x000069A4
		// Note: this type is marked as 'beforefieldinit'.
		static BoxCollider()
		{
			Il2CppClassPointerStore<BoxCollider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "BoxCollider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoxCollider>.NativeClassPtr);
			BoxCollider.NativeMethodInfoPtr_set_center_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxCollider>.NativeClassPtr, 100663367);
			BoxCollider.NativeMethodInfoPtr_set_size_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxCollider>.NativeClassPtr, 100663368);
			BoxCollider.NativeMethodInfoPtr_set_center_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxCollider>.NativeClassPtr, 100663369);
			BoxCollider.NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxCollider>.NativeClassPtr, 100663370);
			BoxCollider.get_center_InjectedDelegateField = IL2CPP.ResolveICall<BoxCollider.get_center_InjectedDelegate>("UnityEngine.BoxCollider::get_center_Injected");
			BoxCollider.get_size_InjectedDelegateField = IL2CPP.ResolveICall<BoxCollider.get_size_InjectedDelegate>("UnityEngine.BoxCollider::get_size_Injected");
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00008022 File Offset: 0x00006222
		public BoxCollider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00008844 File Offset: 0x00006A44
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00008866 File Offset: 0x00006A66
		public Vector3 extents
		{
			get
			{
				return this.size * 0.5f;
			}
			set
			{
				this.size = value * 2f;
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000088AA File Offset: 0x00006AAA
		public void get_center_Injected(out Vector3 ret)
		{
			BoxCollider.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000088C0 File Offset: 0x00006AC0
		public void get_size_Injected(out Vector3 ret)
		{
			BoxCollider.get_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_set_center_Public_set_Void_Vector3_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_set_size_Public_set_Void_Vector3_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_set_center_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04000130 RID: 304
		private static readonly BoxCollider.get_center_InjectedDelegate get_center_InjectedDelegateField;

		// Token: 0x04000131 RID: 305
		private static readonly BoxCollider.get_size_InjectedDelegate get_size_InjectedDelegateField;

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x0600038C RID: 908
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x0600038E RID: 910
		private delegate void get_size_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
