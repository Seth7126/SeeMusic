using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000077 RID: 119
	public class TrackCollection : Object
	{
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x0002D794 File Offset: 0x0002B994
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x0002D7F0 File Offset: 0x0002B9F0
		public unsafe virtual TrackType TrackType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_get_TrackType_Public_Virtual_New_get_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackCollection.NativeMethodInfoPtr_set_TrackType_Private_set_Void_TrackType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0002D844 File Offset: 0x0002BA44
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002D8A0 File Offset: 0x0002BAA0
		[CallerCount(0)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_GetEnumerator_Public_Abstract_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0002D904 File Offset: 0x0002BB04
		[CallerCount(0)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_Clear_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0002D954 File Offset: 0x0002BB54
		[CallerCount(0)]
		public unsafe virtual void Add(TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_Add_Internal_Abstract_Virtual_New_Void_TrackBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0002D9B8 File Offset: 0x0002BBB8
		[CallerCount(0)]
		public unsafe virtual bool HasActiveTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_HasActiveTrack_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0002DA14 File Offset: 0x0002BC14
		[CallerCount(0)]
		public unsafe virtual bool IsActiveTrack(TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_IsActiveTrack_Internal_Abstract_Virtual_New_Boolean_TrackBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0002DA88 File Offset: 0x0002BC88
		[CallerCount(0)]
		public unsafe virtual void SetActiveTrack(TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_SetActiveTrack_Internal_Abstract_Virtual_New_Void_TrackBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0002DAEC File Offset: 0x0002BCEC
		[CallerCount(0)]
		public unsafe virtual void SetFirstTrackActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection.NativeMethodInfoPtr_SetFirstTrackActive_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0002DB3C File Offset: 0x0002BD3C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackCollection.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0002DB88 File Offset: 0x0002BD88
		// Note: this type is marked as 'beforefieldinit'.
		static TrackCollection()
		{
			Il2CppClassPointerStore<TrackCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TrackCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr);
			TrackCollection.NativeFieldInfoPtr_field_Private_TrackType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, "<TrackType>k__BackingField");
			TrackCollection.NativeMethodInfoPtr_get_TrackType_Public_Virtual_New_get_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664469);
			TrackCollection.NativeMethodInfoPtr_set_TrackType_Private_set_Void_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664470);
			TrackCollection.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664471);
			TrackCollection.NativeMethodInfoPtr_GetEnumerator_Public_Abstract_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664472);
			TrackCollection.NativeMethodInfoPtr_Clear_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664473);
			TrackCollection.NativeMethodInfoPtr_Add_Internal_Abstract_Virtual_New_Void_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664474);
			TrackCollection.NativeMethodInfoPtr_HasActiveTrack_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664475);
			TrackCollection.NativeMethodInfoPtr_IsActiveTrack_Internal_Abstract_Virtual_New_Boolean_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664476);
			TrackCollection.NativeMethodInfoPtr_SetActiveTrack_Internal_Abstract_Virtual_New_Void_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664477);
			TrackCollection.NativeMethodInfoPtr_SetFirstTrackActive_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664478);
			TrackCollection.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection>.NativeClassPtr, 100664479);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public TrackCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002DCA8 File Offset: 0x0002BEA8
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0002DCD0 File Offset: 0x0002BED0
		public unsafe TrackType field_Private_TrackType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackCollection.NativeFieldInfoPtr_field_Private_TrackType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackCollection.NativeFieldInfoPtr_field_Private_TrackType_0)) = value;
			}
		}

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TrackType_0;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeMethodInfoPtr_get_TrackType_Public_Virtual_New_get_TrackType_0;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeMethodInfoPtr_set_TrackType_Private_set_Void_TrackType_0;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Abstract_Virtual_New_IEnumerator_0;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Abstract_Virtual_New_Void_TrackBase_0;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeMethodInfoPtr_HasActiveTrack_Internal_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeMethodInfoPtr_IsActiveTrack_Internal_Abstract_Virtual_New_Boolean_TrackBase_0;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveTrack_Internal_Abstract_Virtual_New_Void_TrackBase_0;

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeMethodInfoPtr_SetFirstTrackActive_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
