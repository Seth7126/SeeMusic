using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000078 RID: 120
	public class TrackCollection<T> : TrackCollection where T : TrackBase
	{
		// Token: 0x060008A2 RID: 2210 RVA: 0x0002DCF4 File Offset: 0x0002BEF4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1060575, RefRangeEnd = 1060578, XrefRangeStart = 1060570, XrefRangeEnd = 1060575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackCollection<T>.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0002DD40 File Offset: 0x0002BF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060578, XrefRangeEnd = 1060580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000264 RID: 612
		public unsafe T this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060580, XrefRangeEnd = 1060581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackCollection<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0002DE04 File Offset: 0x0002C004
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0002DE54 File Offset: 0x0002C054
		public unsafe T ActiveTrack
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackCollection<T>.NativeMethodInfoPtr_get_ActiveTrack_Internal_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TrackCollection<T>.NativeMethodInfoPtr_set_ActiveTrack_Internal_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0002DEEC File Offset: 0x0002C0EC
		[CallerCount(0)]
		public unsafe override bool HasActiveTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_HasActiveTrack_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002DF48 File Offset: 0x0002C148
		[CallerCount(0)]
		public unsafe override bool IsActiveTrack(TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_IsActiveTrack_Internal_Virtual_Boolean_TrackBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0002DFBC File Offset: 0x0002C1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060581, XrefRangeEnd = 1060582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_Clear_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0002E00C File Offset: 0x0002C20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060582, XrefRangeEnd = 1060588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Add(TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_Add_Internal_Virtual_Void_TrackBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0002E070 File Offset: 0x0002C270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060588, XrefRangeEnd = 1060593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetActiveTrack(TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_SetActiveTrack_Internal_Virtual_Void_TrackBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002E0D4 File Offset: 0x0002C2D4
		[CallerCount(0)]
		public unsafe override void SetFirstTrackActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_SetFirstTrackActive_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0002E124 File Offset: 0x0002C324
		public unsafe override int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060593, XrefRangeEnd = 1060594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackCollection<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002E180 File Offset: 0x0002C380
		// Note: this type is marked as 'beforefieldinit'.
		static TrackCollection()
		{
			Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TrackCollection`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr);
			TrackCollection<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, "<ActiveTrack>k__BackingField");
			TrackCollection<T>.NativeFieldInfoPtr__tracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, "_tracks");
			TrackCollection<T>.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664480);
			TrackCollection<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664481);
			TrackCollection<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664482);
			TrackCollection<T>.NativeMethodInfoPtr_get_ActiveTrack_Internal_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664483);
			TrackCollection<T>.NativeMethodInfoPtr_set_ActiveTrack_Internal_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664484);
			TrackCollection<T>.NativeMethodInfoPtr_HasActiveTrack_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664485);
			TrackCollection<T>.NativeMethodInfoPtr_IsActiveTrack_Internal_Virtual_Boolean_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664486);
			TrackCollection<T>.NativeMethodInfoPtr_Clear_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664487);
			TrackCollection<T>.NativeMethodInfoPtr_Add_Internal_Virtual_Void_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664488);
			TrackCollection<T>.NativeMethodInfoPtr_SetActiveTrack_Internal_Virtual_Void_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664489);
			TrackCollection<T>.NativeMethodInfoPtr_SetFirstTrackActive_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664490);
			TrackCollection<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackCollection<T>>.NativeClassPtr, 100664491);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0002E303 File Offset: 0x0002C503
		public TrackCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0002E30C File Offset: 0x0002C50C
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x0002E338 File Offset: 0x0002C538
		public unsafe T field_Private_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackCollection<T>.NativeFieldInfoPtr_field_Private_T_0);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackCollection<T>.NativeFieldInfoPtr_field_Private_T_0);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0002E3F4 File Offset: 0x0002C5F4
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x0002E428 File Offset: 0x0002C628
		public unsafe List<T> _tracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackCollection<T>.NativeFieldInfoPtr__tracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackCollection<T>.NativeFieldInfoPtr__tracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeFieldInfoPtr__tracks;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0;

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeMethodInfoPtr_get_ActiveTrack_Internal_get_T_0;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeMethodInfoPtr_set_ActiveTrack_Internal_set_Void_T_0;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeMethodInfoPtr_HasActiveTrack_Internal_Virtual_Boolean_0;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeMethodInfoPtr_IsActiveTrack_Internal_Virtual_Boolean_TrackBase_0;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Virtual_Void_0;

		// Token: 0x04000808 RID: 2056
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Virtual_Void_TrackBase_0;

		// Token: 0x04000809 RID: 2057
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveTrack_Internal_Virtual_Void_TrackBase_0;

		// Token: 0x0400080A RID: 2058
		private static readonly IntPtr NativeMethodInfoPtr_SetFirstTrackActive_Internal_Virtual_Void_0;

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0;
	}
}
