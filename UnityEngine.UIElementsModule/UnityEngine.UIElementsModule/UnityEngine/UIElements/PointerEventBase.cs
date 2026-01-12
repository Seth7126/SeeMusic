using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021F RID: 543
	public class PointerEventBase<T> : EventBase<T> where T : PointerEventBase<T>, new()
	{
		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x00083500 File Offset: 0x00081700
		// (set) Token: 0x06001B9B RID: 7067 RVA: 0x00083550 File Offset: 0x00081750
		public unsafe virtual int pointerId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_pointerId_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x000835A4 File Offset: 0x000817A4
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x000835F0 File Offset: 0x000817F0
		public unsafe virtual string pointerType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_pointerType_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_pointerType_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x0008364C File Offset: 0x0008184C
		// (set) Token: 0x06001B9F RID: 7071 RVA: 0x0008369C File Offset: 0x0008189C
		public unsafe virtual bool isPrimary
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_isPrimary_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_isPrimary_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x000836F0 File Offset: 0x000818F0
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x00083740 File Offset: 0x00081940
		public unsafe virtual int button
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_button_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_button_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x00083794 File Offset: 0x00081994
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x000837E4 File Offset: 0x000819E4
		public unsafe virtual int pressedButtons
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_pressedButtons_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_pressedButtons_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00083838 File Offset: 0x00081A38
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x00083888 File Offset: 0x00081A88
		public unsafe virtual Vector3 position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_position_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_position_Protected_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x000838DC File Offset: 0x00081ADC
		// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x0008392C File Offset: 0x00081B2C
		public unsafe virtual Vector3 localPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_localPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_localPosition_Protected_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x00083980 File Offset: 0x00081B80
		// (set) Token: 0x06001BA9 RID: 7081 RVA: 0x000839D0 File Offset: 0x00081BD0
		public unsafe virtual Vector3 deltaPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_deltaPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_deltaPosition_Protected_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001BAA RID: 7082 RVA: 0x00083A24 File Offset: 0x00081C24
		// (set) Token: 0x06001BAB RID: 7083 RVA: 0x00083A74 File Offset: 0x00081C74
		public unsafe virtual float deltaTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_deltaTime_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_deltaTime_Protected_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001BAC RID: 7084 RVA: 0x00083AC8 File Offset: 0x00081CC8
		// (set) Token: 0x06001BAD RID: 7085 RVA: 0x00083B18 File Offset: 0x00081D18
		public unsafe virtual int clickCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_clickCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_clickCount_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x00083B6C File Offset: 0x00081D6C
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x00083BBC File Offset: 0x00081DBC
		public unsafe virtual float pressure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_pressure_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_pressure_Protected_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x00083C10 File Offset: 0x00081E10
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x00083C60 File Offset: 0x00081E60
		public unsafe virtual float tangentialPressure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_tangentialPressure_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_tangentialPressure_Protected_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x00083CB4 File Offset: 0x00081EB4
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x00083D04 File Offset: 0x00081F04
		public unsafe virtual float altitudeAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_altitudeAngle_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_altitudeAngle_Protected_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x00083D58 File Offset: 0x00081F58
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x00083DA8 File Offset: 0x00081FA8
		public unsafe virtual float azimuthAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_azimuthAngle_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_azimuthAngle_Protected_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x00083DFC File Offset: 0x00081FFC
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x00083E4C File Offset: 0x0008204C
		public unsafe virtual float twist
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_twist_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_twist_Protected_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x00083EA0 File Offset: 0x000820A0
		// (set) Token: 0x06001BB9 RID: 7097 RVA: 0x00083EF0 File Offset: 0x000820F0
		public unsafe virtual Vector2 radius
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_radius_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_radius_Protected_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x00083F44 File Offset: 0x00082144
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x00083F94 File Offset: 0x00082194
		public unsafe virtual Vector2 radiusVariance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_radiusVariance_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_radiusVariance_Protected_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x00083FE8 File Offset: 0x000821E8
		// (set) Token: 0x06001BBD RID: 7101 RVA: 0x00084038 File Offset: 0x00082238
		public unsafe virtual EventModifiers modifiers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_modifiers_Public_Virtual_Final_New_get_EventModifiers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_set_modifiers_Protected_set_Void_EventModifiers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x0008408C File Offset: 0x0008228C
		public unsafe virtual bool shiftKey
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 650189, RefRangeEnd = 650197, XrefRangeStart = 650189, XrefRangeEnd = 650197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_shiftKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x000840DC File Offset: 0x000822DC
		public unsafe virtual bool ctrlKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_ctrlKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x0008412C File Offset: 0x0008232C
		public unsafe virtual bool commandKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_commandKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x0008417C File Offset: 0x0008237C
		public unsafe virtual bool altKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_altKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x000841CC File Offset: 0x000823CC
		public unsafe virtual bool actionKey
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 650198, RefRangeEnd = 650202, XrefRangeStart = 650198, XrefRangeEnd = 650202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_get_actionKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x0008421C File Offset: 0x0008241C
		// (set) Token: 0x06001BC4 RID: 7108 RVA: 0x0008426C File Offset: 0x0008246C
		public unsafe virtual bool UnityEngine.UIElements.IPointerEventInternal.triggeredByOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_get_triggeredByOS_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_set_triggeredByOS_Private_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x000842C0 File Offset: 0x000824C0
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x00084310 File Offset: 0x00082510
		public unsafe virtual bool UnityEngine.UIElements.IPointerEventInternal.recomputeTopElementUnderPointer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_get_recomputeTopElementUnderPointer_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_set_recomputeTopElementUnderPointer_Private_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00084364 File Offset: 0x00082564
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 650203, RefRangeEnd = 650211, XrefRangeStart = 650203, XrefRangeEnd = 650211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000843B4 File Offset: 0x000825B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651376, XrefRangeEnd = 651397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x000843F8 File Offset: 0x000825F8
		// (set) Token: 0x06001BCA RID: 7114 RVA: 0x0008445C File Offset: 0x0008265C
		public unsafe override IEventHandler currentTarget
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerEventBase<T>.NativeMethodInfoPtr_get_currentTarget_Public_Virtual_get_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651397, XrefRangeEnd = 651402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerEventBase<T>.NativeMethodInfoPtr_set_currentTarget_Internal_Virtual_set_Void_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000844C0 File Offset: 0x000826C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651402, XrefRangeEnd = 651403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMouse(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_IsMouse_Private_Static_Boolean_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x00084518 File Offset: 0x00082718
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 651553, RefRangeEnd = 651557, XrefRangeStart = 651403, XrefRangeEnd = 651553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x00084570 File Offset: 0x00082770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 651658, RefRangeEnd = 651659, XrefRangeStart = 651557, XrefRangeEnd = 651658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(Touch touch, EventModifiers modifiers = EventModifiers.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref touch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref modifiers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_Touch_EventModifiers_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000845D4 File Offset: 0x000827D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651679, RefRangeEnd = 651681, XrefRangeStart = 651659, XrefRangeEnd = 651679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(IPointerEvent triggerEvent, Vector2 position, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Internal_Static_T_IPointerEvent_Vector2_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x00084650 File Offset: 0x00082850
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 651768, RefRangeEnd = 651773, XrefRangeStart = 651681, XrefRangeEnd = 651768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(IPointerEvent triggerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IPointerEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000846A8 File Offset: 0x000828A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651773, XrefRangeEnd = 651784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PreDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerEventBase<T>.NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x0008470C File Offset: 0x0008290C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 651800, RefRangeEnd = 651804, XrefRangeStart = 651784, XrefRangeEnd = 651800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PostDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerEventBase<T>.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x00084770 File Offset: 0x00082970
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 651806, RefRangeEnd = 651816, XrefRangeStart = 651804, XrefRangeEnd = 651806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerEventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000847BC File Offset: 0x000829BC
		// Note: this type is marked as 'beforefieldinit'.
		static PointerEventBase()
		{
			Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerEventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr);
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<pointerId>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<pointerType>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<isPrimary>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<button>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<pressedButtons>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<position>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<localPosition>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<deltaPosition>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<deltaTime>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<clickCount>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<pressure>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<tangentialPressure>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<altitudeAngle>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<azimuthAngle>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<twist>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<radius>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<radiusVariance>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_EventModifiers_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<modifiers>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<UnityEngine.UIElements.IPointerEventInternal.triggeredByOS>k__BackingField");
			PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, "<UnityEngine.UIElements.IPointerEventInternal.recomputeTopElementUnderPointer>k__BackingField");
			PointerEventBase<T>.NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666518);
			PointerEventBase<T>.NativeMethodInfoPtr_set_pointerId_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666519);
			PointerEventBase<T>.NativeMethodInfoPtr_get_pointerType_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666520);
			PointerEventBase<T>.NativeMethodInfoPtr_set_pointerType_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666521);
			PointerEventBase<T>.NativeMethodInfoPtr_get_isPrimary_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666522);
			PointerEventBase<T>.NativeMethodInfoPtr_set_isPrimary_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666523);
			PointerEventBase<T>.NativeMethodInfoPtr_get_button_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666524);
			PointerEventBase<T>.NativeMethodInfoPtr_set_button_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666525);
			PointerEventBase<T>.NativeMethodInfoPtr_get_pressedButtons_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666526);
			PointerEventBase<T>.NativeMethodInfoPtr_set_pressedButtons_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666527);
			PointerEventBase<T>.NativeMethodInfoPtr_get_position_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666528);
			PointerEventBase<T>.NativeMethodInfoPtr_set_position_Protected_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666529);
			PointerEventBase<T>.NativeMethodInfoPtr_get_localPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666530);
			PointerEventBase<T>.NativeMethodInfoPtr_set_localPosition_Protected_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666531);
			PointerEventBase<T>.NativeMethodInfoPtr_get_deltaPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666532);
			PointerEventBase<T>.NativeMethodInfoPtr_set_deltaPosition_Protected_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666533);
			PointerEventBase<T>.NativeMethodInfoPtr_get_deltaTime_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666534);
			PointerEventBase<T>.NativeMethodInfoPtr_set_deltaTime_Protected_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666535);
			PointerEventBase<T>.NativeMethodInfoPtr_get_clickCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666536);
			PointerEventBase<T>.NativeMethodInfoPtr_set_clickCount_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666537);
			PointerEventBase<T>.NativeMethodInfoPtr_get_pressure_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666538);
			PointerEventBase<T>.NativeMethodInfoPtr_set_pressure_Protected_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666539);
			PointerEventBase<T>.NativeMethodInfoPtr_get_tangentialPressure_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666540);
			PointerEventBase<T>.NativeMethodInfoPtr_set_tangentialPressure_Protected_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666541);
			PointerEventBase<T>.NativeMethodInfoPtr_get_altitudeAngle_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666542);
			PointerEventBase<T>.NativeMethodInfoPtr_set_altitudeAngle_Protected_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666543);
			PointerEventBase<T>.NativeMethodInfoPtr_get_azimuthAngle_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666544);
			PointerEventBase<T>.NativeMethodInfoPtr_set_azimuthAngle_Protected_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666545);
			PointerEventBase<T>.NativeMethodInfoPtr_get_twist_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666546);
			PointerEventBase<T>.NativeMethodInfoPtr_set_twist_Protected_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666547);
			PointerEventBase<T>.NativeMethodInfoPtr_get_radius_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666548);
			PointerEventBase<T>.NativeMethodInfoPtr_set_radius_Protected_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666549);
			PointerEventBase<T>.NativeMethodInfoPtr_get_radiusVariance_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666550);
			PointerEventBase<T>.NativeMethodInfoPtr_set_radiusVariance_Protected_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666551);
			PointerEventBase<T>.NativeMethodInfoPtr_get_modifiers_Public_Virtual_Final_New_get_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666552);
			PointerEventBase<T>.NativeMethodInfoPtr_set_modifiers_Protected_set_Void_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666553);
			PointerEventBase<T>.NativeMethodInfoPtr_get_shiftKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666554);
			PointerEventBase<T>.NativeMethodInfoPtr_get_ctrlKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666555);
			PointerEventBase<T>.NativeMethodInfoPtr_get_commandKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666556);
			PointerEventBase<T>.NativeMethodInfoPtr_get_altKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666557);
			PointerEventBase<T>.NativeMethodInfoPtr_get_actionKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666558);
			PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_get_triggeredByOS_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666559);
			PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_set_triggeredByOS_Private_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666560);
			PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_get_recomputeTopElementUnderPointer_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666561);
			PointerEventBase<T>.NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_set_recomputeTopElementUnderPointer_Private_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666562);
			PointerEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666563);
			PointerEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666564);
			PointerEventBase<T>.NativeMethodInfoPtr_get_currentTarget_Public_Virtual_get_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666565);
			PointerEventBase<T>.NativeMethodInfoPtr_set_currentTarget_Internal_Virtual_set_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666566);
			PointerEventBase<T>.NativeMethodInfoPtr_IsMouse_Private_Static_Boolean_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666567);
			PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666568);
			PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_Touch_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666569);
			PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Internal_Static_T_IPointerEvent_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666570);
			PointerEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666571);
			PointerEventBase<T>.NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666572);
			PointerEventBase<T>.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666573);
			PointerEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventBase<T>>.NativeClassPtr, 100666574);
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x00073A6B File Offset: 0x00071C6B
		public PointerEventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x00084E2C File Offset: 0x0008302C
		// (set) Token: 0x06001BD6 RID: 7126 RVA: 0x00084E54 File Offset: 0x00083054
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x00084E78 File Offset: 0x00083078
		// (set) Token: 0x06001BD8 RID: 7128 RVA: 0x00084EA1 File Offset: 0x000830A1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x00084EC8 File Offset: 0x000830C8
		// (set) Token: 0x06001BDA RID: 7130 RVA: 0x00084EF0 File Offset: 0x000830F0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x00084F14 File Offset: 0x00083114
		// (set) Token: 0x06001BDC RID: 7132 RVA: 0x00084F3C File Offset: 0x0008313C
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x00084F60 File Offset: 0x00083160
		// (set) Token: 0x06001BDE RID: 7134 RVA: 0x00084F88 File Offset: 0x00083188
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x00084FAC File Offset: 0x000831AC
		// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x00084FD4 File Offset: 0x000831D4
		public unsafe Vector3 field_Private_Vector3_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x00084FF8 File Offset: 0x000831F8
		// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x00085020 File Offset: 0x00083220
		public unsafe Vector3 field_Private_Vector3_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_1)) = value;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001BE3 RID: 7139 RVA: 0x00085044 File Offset: 0x00083244
		// (set) Token: 0x06001BE4 RID: 7140 RVA: 0x0008506C File Offset: 0x0008326C
		public unsafe Vector3 field_Private_Vector3_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector3_2)) = value;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x00085090 File Offset: 0x00083290
		// (set) Token: 0x06001BE6 RID: 7142 RVA: 0x000850B8 File Offset: 0x000832B8
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x000850DC File Offset: 0x000832DC
		// (set) Token: 0x06001BE8 RID: 7144 RVA: 0x00085104 File Offset: 0x00083304
		public unsafe int field_Private_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x00085128 File Offset: 0x00083328
		// (set) Token: 0x06001BEA RID: 7146 RVA: 0x00085150 File Offset: 0x00083350
		public unsafe float field_Private_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_1)) = value;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x00085174 File Offset: 0x00083374
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x0008519C File Offset: 0x0008339C
		public unsafe float field_Private_Single_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_2)) = value;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x000851C0 File Offset: 0x000833C0
		// (set) Token: 0x06001BEE RID: 7150 RVA: 0x000851E8 File Offset: 0x000833E8
		public unsafe float field_Private_Single_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_3)) = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x0008520C File Offset: 0x0008340C
		// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x00085234 File Offset: 0x00083434
		public unsafe float field_Private_Single_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_4)) = value;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x00085258 File Offset: 0x00083458
		// (set) Token: 0x06001BF2 RID: 7154 RVA: 0x00085280 File Offset: 0x00083480
		public unsafe float field_Private_Single_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Single_5)) = value;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x000852A4 File Offset: 0x000834A4
		// (set) Token: 0x06001BF4 RID: 7156 RVA: 0x000852CC File Offset: 0x000834CC
		public new unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x000852F0 File Offset: 0x000834F0
		// (set) Token: 0x06001BF6 RID: 7158 RVA: 0x00085318 File Offset: 0x00083518
		public unsafe Vector2 field_Private_Vector2_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector2_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x0008533C File Offset: 0x0008353C
		// (set) Token: 0x06001BF8 RID: 7160 RVA: 0x00085364 File Offset: 0x00083564
		public unsafe EventModifiers field_Private_EventModifiers_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_EventModifiers_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_EventModifiers_0)) = value;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x00085388 File Offset: 0x00083588
		// (set) Token: 0x06001BFA RID: 7162 RVA: 0x000853B0 File Offset: 0x000835B0
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000853D4 File Offset: 0x000835D4
		// (set) Token: 0x06001BFC RID: 7164 RVA: 0x000853FC File Offset: 0x000835FC
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x04001307 RID: 4871
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001308 RID: 4872
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001309 RID: 4873
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400130A RID: 4874
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400130B RID: 4875
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x0400130C RID: 4876
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

		// Token: 0x0400130D RID: 4877
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_1;

		// Token: 0x0400130E RID: 4878
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_2;

		// Token: 0x0400130F RID: 4879
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x04001310 RID: 4880
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x04001311 RID: 4881
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

		// Token: 0x04001312 RID: 4882
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

		// Token: 0x04001313 RID: 4883
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

		// Token: 0x04001314 RID: 4884
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

		// Token: 0x04001315 RID: 4885
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

		// Token: 0x04001316 RID: 4886
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04001317 RID: 4887
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

		// Token: 0x04001318 RID: 4888
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventModifiers_0;

		// Token: 0x04001319 RID: 4889
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400131A RID: 4890
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400131B RID: 4891
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400131C RID: 4892
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerId_Protected_set_Void_Int32_0;

		// Token: 0x0400131D RID: 4893
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerType_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400131E RID: 4894
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerType_Protected_set_Void_String_0;

		// Token: 0x0400131F RID: 4895
		private static readonly IntPtr NativeMethodInfoPtr_get_isPrimary_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001320 RID: 4896
		private static readonly IntPtr NativeMethodInfoPtr_set_isPrimary_Protected_set_Void_Boolean_0;

		// Token: 0x04001321 RID: 4897
		private static readonly IntPtr NativeMethodInfoPtr_get_button_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001322 RID: 4898
		private static readonly IntPtr NativeMethodInfoPtr_set_button_Protected_set_Void_Int32_0;

		// Token: 0x04001323 RID: 4899
		private static readonly IntPtr NativeMethodInfoPtr_get_pressedButtons_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001324 RID: 4900
		private static readonly IntPtr NativeMethodInfoPtr_set_pressedButtons_Protected_set_Void_Int32_0;

		// Token: 0x04001325 RID: 4901
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04001326 RID: 4902
		private static readonly IntPtr NativeMethodInfoPtr_set_position_Protected_set_Void_Vector3_0;

		// Token: 0x04001327 RID: 4903
		private static readonly IntPtr NativeMethodInfoPtr_get_localPosition_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04001328 RID: 4904
		private static readonly IntPtr NativeMethodInfoPtr_set_localPosition_Protected_set_Void_Vector3_0;

		// Token: 0x04001329 RID: 4905
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaPosition_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400132A RID: 4906
		private static readonly IntPtr NativeMethodInfoPtr_set_deltaPosition_Protected_set_Void_Vector3_0;

		// Token: 0x0400132B RID: 4907
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x0400132C RID: 4908
		private static readonly IntPtr NativeMethodInfoPtr_set_deltaTime_Protected_set_Void_Single_0;

		// Token: 0x0400132D RID: 4909
		private static readonly IntPtr NativeMethodInfoPtr_get_clickCount_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400132E RID: 4910
		private static readonly IntPtr NativeMethodInfoPtr_set_clickCount_Protected_set_Void_Int32_0;

		// Token: 0x0400132F RID: 4911
		private static readonly IntPtr NativeMethodInfoPtr_get_pressure_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04001330 RID: 4912
		private static readonly IntPtr NativeMethodInfoPtr_set_pressure_Protected_set_Void_Single_0;

		// Token: 0x04001331 RID: 4913
		private static readonly IntPtr NativeMethodInfoPtr_get_tangentialPressure_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04001332 RID: 4914
		private static readonly IntPtr NativeMethodInfoPtr_set_tangentialPressure_Protected_set_Void_Single_0;

		// Token: 0x04001333 RID: 4915
		private static readonly IntPtr NativeMethodInfoPtr_get_altitudeAngle_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04001334 RID: 4916
		private static readonly IntPtr NativeMethodInfoPtr_set_altitudeAngle_Protected_set_Void_Single_0;

		// Token: 0x04001335 RID: 4917
		private static readonly IntPtr NativeMethodInfoPtr_get_azimuthAngle_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04001336 RID: 4918
		private static readonly IntPtr NativeMethodInfoPtr_set_azimuthAngle_Protected_set_Void_Single_0;

		// Token: 0x04001337 RID: 4919
		private static readonly IntPtr NativeMethodInfoPtr_get_twist_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04001338 RID: 4920
		private static readonly IntPtr NativeMethodInfoPtr_set_twist_Protected_set_Void_Single_0;

		// Token: 0x04001339 RID: 4921
		private static readonly IntPtr NativeMethodInfoPtr_get_radius_Public_Virtual_Final_New_get_Vector2_0;

		// Token: 0x0400133A RID: 4922
		private static readonly IntPtr NativeMethodInfoPtr_set_radius_Protected_set_Void_Vector2_0;

		// Token: 0x0400133B RID: 4923
		private static readonly IntPtr NativeMethodInfoPtr_get_radiusVariance_Public_Virtual_Final_New_get_Vector2_0;

		// Token: 0x0400133C RID: 4924
		private static readonly IntPtr NativeMethodInfoPtr_set_radiusVariance_Protected_set_Void_Vector2_0;

		// Token: 0x0400133D RID: 4925
		private static readonly IntPtr NativeMethodInfoPtr_get_modifiers_Public_Virtual_Final_New_get_EventModifiers_0;

		// Token: 0x0400133E RID: 4926
		private static readonly IntPtr NativeMethodInfoPtr_set_modifiers_Protected_set_Void_EventModifiers_0;

		// Token: 0x0400133F RID: 4927
		private static readonly IntPtr NativeMethodInfoPtr_get_shiftKey_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001340 RID: 4928
		private static readonly IntPtr NativeMethodInfoPtr_get_ctrlKey_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001341 RID: 4929
		private static readonly IntPtr NativeMethodInfoPtr_get_commandKey_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001342 RID: 4930
		private static readonly IntPtr NativeMethodInfoPtr_get_altKey_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001343 RID: 4931
		private static readonly IntPtr NativeMethodInfoPtr_get_actionKey_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001344 RID: 4932
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_get_triggeredByOS_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001345 RID: 4933
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_set_triggeredByOS_Private_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04001346 RID: 4934
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_get_recomputeTopElementUnderPointer_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001347 RID: 4935
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IPointerEventInternal_set_recomputeTopElementUnderPointer_Private_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04001348 RID: 4936
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001349 RID: 4937
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x0400134A RID: 4938
		private static readonly IntPtr NativeMethodInfoPtr_get_currentTarget_Public_Virtual_get_IEventHandler_0;

		// Token: 0x0400134B RID: 4939
		private static readonly IntPtr NativeMethodInfoPtr_set_currentTarget_Internal_Virtual_set_Void_IEventHandler_0;

		// Token: 0x0400134C RID: 4940
		private static readonly IntPtr NativeMethodInfoPtr_IsMouse_Private_Static_Boolean_Event_0;

		// Token: 0x0400134D RID: 4941
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_Event_0;

		// Token: 0x0400134E RID: 4942
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_Touch_EventModifiers_0;

		// Token: 0x0400134F RID: 4943
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_T_IPointerEvent_Vector2_Int32_0;

		// Token: 0x04001350 RID: 4944
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_IPointerEvent_0;

		// Token: 0x04001351 RID: 4945
		private static readonly IntPtr NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_Void_IPanel_0;

		// Token: 0x04001352 RID: 4946
		private static readonly IntPtr NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0;

		// Token: 0x04001353 RID: 4947
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
