using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class MediaPath : Object
	{
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001F398 File Offset: 0x0001D598
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001F3E8 File Offset: 0x0001D5E8
		public unsafe MediaPathType PathType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_get_PathType_Public_get_MediaPathType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_set_PathType_Internal_set_Void_MediaPathType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001F43C File Offset: 0x0001D63C
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0001F488 File Offset: 0x0001D688
		public unsafe string Path
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_get_Path_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_set_Path_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001F4E4 File Offset: 0x0001D6E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1058711, RefRangeEnd = 1058714, XrefRangeStart = 1058705, XrefRangeEnd = 1058711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPath()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPath>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001F530 File Offset: 0x0001D730
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1058720, RefRangeEnd = 1058722, XrefRangeStart = 1058714, XrefRangeEnd = 1058720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPath(MediaPath copy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPath>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(copy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr__ctor_Public_Void_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001F594 File Offset: 0x0001D794
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1058727, RefRangeEnd = 1058730, XrefRangeStart = 1058722, XrefRangeEnd = 1058727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPath(string path, MediaPathType pathType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPath>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pathType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr__ctor_Public_Void_String_MediaPathType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001F60C File Offset: 0x0001D80C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058740, RefRangeEnd = 1058741, XrefRangeStart = 1058730, XrefRangeEnd = 1058740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetResolvedFullPath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_GetResolvedFullPath_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001F658 File Offset: 0x0001D858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058741, RefRangeEnd = 1058742, XrefRangeStart = 1058741, XrefRangeEnd = 1058741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(MediaPath a, MediaPath b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_MediaPath_MediaPath_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001F6C8 File Offset: 0x0001D8C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1058742, RefRangeEnd = 1058746, XrefRangeStart = 1058742, XrefRangeEnd = 1058742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(MediaPath a, MediaPath b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPath.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_MediaPath_MediaPath_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001F738 File Offset: 0x0001D938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058746, XrefRangeEnd = 1058755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPath.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001F7AC File Offset: 0x0001D9AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058755, XrefRangeEnd = 1058756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPath.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001F808 File Offset: 0x0001DA08
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPath()
		{
			Il2CppClassPointerStore<MediaPath>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaPath");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPath>.NativeClassPtr);
			MediaPath.NativeFieldInfoPtr__pathType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, "_pathType");
			MediaPath.NativeFieldInfoPtr__path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, "_path");
			MediaPath.NativeMethodInfoPtr_get_PathType_Public_get_MediaPathType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664062);
			MediaPath.NativeMethodInfoPtr_set_PathType_Internal_set_Void_MediaPathType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664063);
			MediaPath.NativeMethodInfoPtr_get_Path_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664064);
			MediaPath.NativeMethodInfoPtr_set_Path_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664065);
			MediaPath.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664066);
			MediaPath.NativeMethodInfoPtr__ctor_Public_Void_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664067);
			MediaPath.NativeMethodInfoPtr__ctor_Public_Void_String_MediaPathType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664068);
			MediaPath.NativeMethodInfoPtr_GetResolvedFullPath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664069);
			MediaPath.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_MediaPath_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664070);
			MediaPath.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_MediaPath_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664071);
			MediaPath.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664072);
			MediaPath.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPath>.NativeClassPtr, 100664073);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public MediaPath(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001F950 File Offset: 0x0001DB50
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001F978 File Offset: 0x0001DB78
		public unsafe MediaPathType _pathType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPath.NativeFieldInfoPtr__pathType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPath.NativeFieldInfoPtr__pathType)) = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001F99C File Offset: 0x0001DB9C
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0001F9C5 File Offset: 0x0001DBC5
		public unsafe string _path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPath.NativeFieldInfoPtr__path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPath.NativeFieldInfoPtr__path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr__pathType;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr__path;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_get_PathType_Public_get_MediaPathType_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_set_PathType_Internal_set_Void_MediaPathType_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_get_Path_Public_get_String_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_set_Path_Internal_set_Void_String_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaPath_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_MediaPathType_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_GetResolvedFullPath_Public_String_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_MediaPath_MediaPath_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_MediaPath_MediaPath_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
