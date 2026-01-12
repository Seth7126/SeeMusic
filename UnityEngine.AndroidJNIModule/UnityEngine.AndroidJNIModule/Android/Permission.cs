using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Android
{
	// Token: 0x02000056 RID: 86
	[StructLayout(2)]
	public struct Permission
	{
		// Token: 0x0600024E RID: 590 RVA: 0x0000D858 File Offset: 0x0000BA58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1151686, RefRangeEnd = 1151689, XrefRangeStart = 1151686, XrefRangeEnd = 1151686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasUserAuthorizedPermission(string permission)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(permission);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Permission.NativeMethodInfoPtr_HasUserAuthorizedPermission_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000D8B0 File Offset: 0x0000BAB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1151694, RefRangeEnd = 1151695, XrefRangeStart = 1151689, XrefRangeEnd = 1151694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequestUserPermission(string permission)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(permission);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Permission.NativeMethodInfoPtr_RequestUserPermission_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000D8FC File Offset: 0x0000BAFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequestUserPermissions(Il2CppStringArray permissions, PermissionCallbacks callbacks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(permissions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callbacks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Permission.NativeMethodInfoPtr_RequestUserPermissions_Public_Static_Void_Il2CppStringArray_PermissionCallbacks_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000D960 File Offset: 0x0000BB60
		// Note: this type is marked as 'beforefieldinit'.
		static Permission()
		{
			Il2CppClassPointerStore<Permission>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine.Android", "Permission");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Permission>.NativeClassPtr);
			Permission.NativeMethodInfoPtr_HasUserAuthorizedPermission_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Permission>.NativeClassPtr, 100663615);
			Permission.NativeMethodInfoPtr_RequestUserPermission_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Permission>.NativeClassPtr, 100663616);
			Permission.NativeMethodInfoPtr_RequestUserPermissions_Public_Static_Void_Il2CppStringArray_PermissionCallbacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Permission>.NativeClassPtr, 100663617);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000D9CC File Offset: 0x0000BBCC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Permission>.NativeClassPtr, ref this));
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000D849 File Offset: 0x0000BA49
		public static AndroidJavaObject GetUnityPermissions()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000D9E0 File Offset: 0x0000BBE0
		public static void RequestUserPermissions(Il2CppStringArray permissions)
		{
			bool flag = permissions == null || permissions.Length == 0;
			if (!flag)
			{
				Permission.RequestUserPermissions(permissions, null);
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000DA08 File Offset: 0x0000BC08
		public static void RequestUserPermission(string permission, PermissionCallbacks callbacks)
		{
			bool flag = permission == null;
			if (!flag)
			{
				Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(1L);
				il2CppReferenceArray[0] = permission;
				Permission.RequestUserPermissions(il2CppReferenceArray, callbacks);
			}
		}

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_HasUserAuthorizedPermission_Public_Static_Boolean_String_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_RequestUserPermission_Public_Static_Void_String_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_RequestUserPermissions_Public_Static_Void_Il2CppStringArray_PermissionCallbacks_0;

		// Token: 0x040001A8 RID: 424
		public const string Camera = "android.permission.CAMERA";

		// Token: 0x040001A9 RID: 425
		public const string Microphone = "android.permission.RECORD_AUDIO";

		// Token: 0x040001AA RID: 426
		public const string FineLocation = "android.permission.ACCESS_FINE_LOCATION";

		// Token: 0x040001AB RID: 427
		public const string CoarseLocation = "android.permission.ACCESS_COARSE_LOCATION";

		// Token: 0x040001AC RID: 428
		public const string ExternalStorageRead = "android.permission.READ_EXTERNAL_STORAGE";

		// Token: 0x040001AD RID: 429
		public const string ExternalStorageWrite = "android.permission.WRITE_EXTERNAL_STORAGE";
	}
}
