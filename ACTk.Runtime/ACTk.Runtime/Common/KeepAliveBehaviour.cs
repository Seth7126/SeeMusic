using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x02000051 RID: 81
	public class KeepAliveBehaviour<T> : MonoBehaviour where T : KeepAliveBehaviour<T>
	{
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00025860 File Offset: 0x00023A60
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x000258A0 File Offset: 0x00023AA0
		public unsafe static T Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100487, XrefRangeEnd = 1100488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeepAliveBehaviour<T>.NativeMethodInfoPtr_get_Instance_Public_Static_get_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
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
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(KeepAliveBehaviour<T>.NativeMethodInfoPtr_set_Instance_Protected_Static_set_Void_T_0, 0, (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00025928 File Offset: 0x00023B28
		public unsafe static T GetOrCreateInstance
		{
			[CallerCount(36)]
			[CachedScanResults(RefRangeStart = 1100516, RefRangeEnd = 1100552, XrefRangeStart = 1100488, XrefRangeEnd = 1100516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeepAliveBehaviour<T>.NativeMethodInfoPtr_get_GetOrCreateInstance_Protected_Static_get_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00025968 File Offset: 0x00023B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100552, XrefRangeEnd = 1100554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000259B8 File Offset: 0x00023BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100554, XrefRangeEnd = 1100578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_Start_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00025A08 File Offset: 0x00023C08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100603, RefRangeEnd = 1100604, XrefRangeStart = 1100578, XrefRangeEnd = 1100603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00025A58 File Offset: 0x00023C58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100609, RefRangeEnd = 1100610, XrefRangeStart = 1100604, XrefRangeEnd = 1100609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_OnSceneLoaded_Protected_Virtual_New_Void_Scene_LoadSceneMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00025ACC File Offset: 0x00023CCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100617, RefRangeEnd = 1100618, XrefRangeStart = 1100610, XrefRangeEnd = 1100617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Init(T instance, string detectorName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(detectorName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_Init_Protected_Virtual_New_Boolean_T_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00025B94 File Offset: 0x00023D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100618, XrefRangeEnd = 1100622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DisposeInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_DisposeInternal_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00025BE4 File Offset: 0x00023DE4
		[CallerCount(0)]
		public unsafe virtual string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeepAliveBehaviour<T>.NativeMethodInfoPtr_GetComponentName_Protected_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00025C3C File Offset: 0x00023E3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1039676, RefRangeEnd = 1039679, XrefRangeStart = 1039676, XrefRangeEnd = 1039679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeepAliveBehaviour()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeepAliveBehaviour<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00025C88 File Offset: 0x00023E88
		// Note: this type is marked as 'beforefieldinit'.
		static KeepAliveBehaviour()
		{
			Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Common", "KeepAliveBehaviour`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr);
			KeepAliveBehaviour<T>.NativeFieldInfoPtr_keepAlive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, "keepAlive");
			KeepAliveBehaviour<T>.NativeFieldInfoPtr_instancesInScene = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, "instancesInScene");
			KeepAliveBehaviour<T>.NativeFieldInfoPtr_field_Private_Static_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, "<Instance>k__BackingField");
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_get_Instance_Public_Static_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664403);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_set_Instance_Protected_Static_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664404);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_get_GetOrCreateInstance_Protected_Static_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664405);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664406);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_Start_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664407);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664408);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_OnSceneLoaded_Protected_Virtual_New_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664409);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_Init_Protected_Virtual_New_Boolean_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664410);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_DisposeInternal_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664411);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr_GetComponentName_Protected_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664412);
			KeepAliveBehaviour<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeepAliveBehaviour<T>>.NativeClassPtr, 100664413);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00025E0B File Offset: 0x0002400B
		public KeepAliveBehaviour(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00025E14 File Offset: 0x00024014
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00025E3C File Offset: 0x0002403C
		public unsafe bool keepAlive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeepAliveBehaviour<T>.NativeFieldInfoPtr_keepAlive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeepAliveBehaviour<T>.NativeFieldInfoPtr_keepAlive)) = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00025E60 File Offset: 0x00024060
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00025E88 File Offset: 0x00024088
		public unsafe int instancesInScene
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeepAliveBehaviour<T>.NativeFieldInfoPtr_instancesInScene);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeepAliveBehaviour<T>.NativeFieldInfoPtr_instancesInScene)) = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00025EAC File Offset: 0x000240AC
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00025ED0 File Offset: 0x000240D0
		public unsafe static T field_Private_Static_T_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeepAliveBehaviour<T>.NativeFieldInfoPtr_field_Private_Static_T_0, (void*)(&intPtr));
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, false);
			}
			set
			{
				IntPtr nativeFieldInfoPtr_field_Private_Static_T_ = KeepAliveBehaviour<T>.NativeFieldInfoPtr_field_Private_Static_T_0;
				ref T ptr2;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					if (!(t is string))
					{
						ref T ptr = (ptr2 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
						if ((ref ptr) != null)
						{
							ptr2 = ref ptr;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr)))
							{
								ptr2 = IL2CPP.il2cpp_object_unbox(ref ptr);
							}
						}
					}
					else
					{
						ptr2 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr2 = ref value;
				}
				IL2CPP.il2cpp_field_static_set_value(nativeFieldInfoPtr_field_Private_Static_T_, (void*)(&ptr2));
			}
		}

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeFieldInfoPtr_keepAlive;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeFieldInfoPtr_instancesInScene;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_T_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_T_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Protected_Static_set_Void_T_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_get_GetOrCreateInstance_Protected_Static_get_T_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Virtual_New_Void_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneLoaded_Protected_Virtual_New_Void_Scene_LoadSceneMode_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_New_Boolean_T_String_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_DisposeInternal_Protected_Virtual_New_Void_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Abstract_Virtual_New_String_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
