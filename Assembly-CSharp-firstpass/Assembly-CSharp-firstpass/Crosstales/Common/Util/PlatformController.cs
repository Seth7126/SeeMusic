using System;
using Crosstales.Common.Model.Enum;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Crosstales.Common.Util
{
	// Token: 0x02000082 RID: 130
	public class PlatformController : MonoBehaviour
	{
		// Token: 0x06000826 RID: 2086 RVA: 0x00027ADC File Offset: 0x00025CDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036457, XrefRangeEnd = 1036466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlatformController.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00027B2C File Offset: 0x00025D2C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00027B70 File Offset: 0x00025D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036466, XrefRangeEnd = 1036474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void selectPlatform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.NativeMethodInfoPtr_selectPlatform_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00027BB4 File Offset: 0x00025DB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036514, RefRangeEnd = 1036516, XrefRangeStart = 1036474, XrefRangeEnd = 1036514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void activateGameObjects()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.NativeMethodInfoPtr_activateGameObjects_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00027BF8 File Offset: 0x00025DF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036556, RefRangeEnd = 1036558, XrefRangeStart = 1036516, XrefRangeEnd = 1036556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void activateScripts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.NativeMethodInfoPtr_activateScripts_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00027C3C File Offset: 0x00025E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036558, XrefRangeEnd = 1036559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00027C88 File Offset: 0x00025E88
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformController()
		{
			Il2CppClassPointerStore<PlatformController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "PlatformController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformController>.NativeClassPtr);
			PlatformController.NativeFieldInfoPtr_Platforms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, "Platforms");
			PlatformController.NativeFieldInfoPtr_Active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, "Active");
			PlatformController.NativeFieldInfoPtr_Objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, "Objects");
			PlatformController.NativeFieldInfoPtr_Scripts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, "Scripts");
			PlatformController.NativeFieldInfoPtr__currentPlatform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, "_currentPlatform");
			PlatformController.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, 100664178);
			PlatformController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, 100664179);
			PlatformController.NativeMethodInfoPtr_selectPlatform_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, 100664180);
			PlatformController.NativeMethodInfoPtr_activateGameObjects_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, 100664181);
			PlatformController.NativeMethodInfoPtr_activateScripts_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, 100664182);
			PlatformController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, 100664183);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00002F80 File Offset: 0x00001180
		public PlatformController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00027D94 File Offset: 0x00025F94
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x00027DC8 File Offset: 0x00025FC8
		public unsafe List<Platform> Platforms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Platforms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Platform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Platforms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00027DF0 File Offset: 0x00025FF0
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x00027E18 File Offset: 0x00026018
		public unsafe bool Active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Active)) = value;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00027E3C File Offset: 0x0002603C
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x00027E70 File Offset: 0x00026070
		public unsafe Il2CppReferenceArray<GameObject> Objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00027E98 File Offset: 0x00026098
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x00027ECC File Offset: 0x000260CC
		public unsafe Il2CppReferenceArray<MonoBehaviour> Scripts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Scripts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MonoBehaviour>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr_Scripts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00027EF4 File Offset: 0x000260F4
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x00027F1C File Offset: 0x0002611C
		public unsafe Platform _currentPlatform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr__currentPlatform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformController.NativeFieldInfoPtr__currentPlatform)) = value;
			}
		}

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeFieldInfoPtr_Platforms;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeFieldInfoPtr_Active;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeFieldInfoPtr_Objects;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr_Scripts;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr__currentPlatform;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_selectPlatform_Protected_Void_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_activateGameObjects_Protected_Void_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_activateScripts_Protected_Void_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000083 RID: 131
		[ObfuscatedName("Crosstales.Common.Util.PlatformController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000838 RID: 2104 RVA: 0x00027F40 File Offset: 0x00026140
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000839 RID: 2105 RVA: 0x00027F8C File Offset: 0x0002618C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036449, XrefRangeEnd = 1036453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _activateGameObjects_b__8_0(GameObject go)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeMethodInfoPtr__activateGameObjects_b__8_0_Internal_Boolean_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083A RID: 2106 RVA: 0x00027FF4 File Offset: 0x000261F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036453, XrefRangeEnd = 1036457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _activateScripts_b__9_0(MonoBehaviour script)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(script);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeMethodInfoPtr__activateScripts_b__9_0_Internal_Boolean_MonoBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083B RID: 2107 RVA: 0x0002805C File Offset: 0x0002625C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique()
			{
				Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlatformController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr);
				PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr, "<>9");
				PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr, "<>9__8_0");
				PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr, "<>9__9_0");
				PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr, 100664185);
				PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeMethodInfoPtr__activateGameObjects_b__8_0_Internal_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr, 100664186);
				PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeMethodInfoPtr__activateScripts_b__9_0_Internal_Boolean_MonoBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>.NativeClassPtr, 100664187);
			}

			// Token: 0x0600083C RID: 2108 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700029D RID: 669
			// (get) Token: 0x0600083D RID: 2109 RVA: 0x00028100 File Offset: 0x00026300
			// (set) Token: 0x0600083E RID: 2110 RVA: 0x0002812B File Offset: 0x0002632B
			public unsafe static PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029E RID: 670
			// (get) Token: 0x0600083F RID: 2111 RVA: 0x00028140 File Offset: 0x00026340
			// (set) Token: 0x06000840 RID: 2112 RVA: 0x0002816B File Offset: 0x0002636B
			public unsafe static Func<GameObject, bool> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GameObject, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029F RID: 671
			// (get) Token: 0x06000841 RID: 2113 RVA: 0x00028180 File Offset: 0x00026380
			// (set) Token: 0x06000842 RID: 2114 RVA: 0x000281AB File Offset: 0x000263AB
			public unsafe static Func<MonoBehaviour, bool> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MonoBehaviour, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlatformController.ObjectCompilerGeneratedNPrivateSealedObFu2GaBoMoFu2BoUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005E3 RID: 1507
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040005E4 RID: 1508
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x040005E5 RID: 1509
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x040005E6 RID: 1510
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005E7 RID: 1511
			private static readonly IntPtr NativeMethodInfoPtr__activateGameObjects_b__8_0_Internal_Boolean_GameObject_0;

			// Token: 0x040005E8 RID: 1512
			private static readonly IntPtr NativeMethodInfoPtr__activateScripts_b__9_0_Internal_Boolean_MonoBehaviour_0;
		}
	}
}
